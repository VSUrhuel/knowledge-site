using AutoMapper;
using Lurnyx.Data;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Models;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.Manager;
using Lurnyx.Services.ServiceModels;
using static Lurnyx.Resources.Constants.Enums;
using Microsoft.AspNetCore.Http;

namespace Lurnyx.Services.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LurnyxDBContext _context;

        public UserService(IUserRepository repository, IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor, LurnyxDBContext context)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        #region Create

         public void RegisterUser(UserViewModel model)
        {
            if (_repository.UserExists(model.Email))
            {
                throw new InvalidDataException(Resources.Messages.Errors.UserExists);
            }

            var user = _mapper.Map<User>(model);
            user.Password = PasswordManager.HashPassword(model.Password);
            user.CreatedAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;

            // Add the user to the context.
            _repository.AddUser(user);
            // Save changes to get the new User ID from the database.
            _unitOfWork.SaveChanges();

            // Now that the user has an ID, set the audit fields.
            // A new user is their own creator.
            user.CreatedBy = user.Id;
            user.UpdatedBy = user.Id;

            // Mark the entity as modified and save again to persist the audit IDs.
            _repository.UpdateUser(user);
            _unitOfWork.SaveChanges();
        }

        public void AddNewUser(UserViewModel model)
        {
            if (_repository.UserExists(model.Email))
            {
                throw new InvalidDataException(Resources.Messages.Errors.UserExists);
            }

            var user = _mapper.Map<User>(model);

            user.Password = PasswordManager.HashPassword("defaultpass");

            user.CreatedAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;

            var currentUserId = GetCurrentUserId();
            user.CreatedBy = currentUserId;
            user.UpdatedBy = currentUserId;
            user.UpdatedByUser = GetCurrentUser();

            _repository.AddUser(user);
            _unitOfWork.SaveChanges();
        }

        #endregion

        #region Read

        public LoginResult AuthenticateUser(string email, string password, ref User user)
        {
            var userFromDb = _repository.GetUsers().FirstOrDefault(x => x.Email == email);

            if (userFromDb != null)
            {
                if (PasswordManager.VerifyPassword(password, userFromDb.Password))
                {
                    user = userFromDb;
                    return LoginResult.Success;
                }
            }

            return LoginResult.Failed;
        }

        public UserViewModel GetUserByEmail(string email)
        {
            var user = _repository.GetUserByEmail(email);
            return _mapper.Map<UserViewModel>(user);
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            }

            return currentUserId;
        }

        private User GetCurrentUser()
        {
            var currentUserId = GetCurrentUserId();
            var user = _repository.GetUserById(currentUserId)
                ?? throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            return user;
        }

        public List<UserViewModel> GetAllUsers()
        {
            var users = _repository.GetUsers().ToList();
            List<UserViewModel> usersViewModels = new List<UserViewModel>();
            foreach (var user in users)
            {
                var userViewModel = _mapper.Map<UserViewModel>(user);

                usersViewModels.Add(userViewModel);
            }
            return usersViewModels;
        }

        public UserViewModel GetUserById(int id)
        {
            var user = _repository.GetUserById(id);
            if (user == null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.UserDoesNotExist);
            }
            return _mapper.Map<UserViewModel>(user);

        }

        public List<UserViewModel> GetUsersExceptSuperAdmin()
        {
            var users = _repository.GetUsers()
                .Where(u => u.Role != UserRole.SUPER_ADMIN)
                .ToList();
            List<UserViewModel> usersViewModels = new List<UserViewModel>();
            foreach (var user in users)
            {
                var userModel = _mapper.Map<UserViewModel>(user);
                usersViewModels.Add(userModel);
            }
            return usersViewModels;
        }

        #endregion

        #region Update

        public void UpdateUser(UserViewModel model)
        {
            var user = _repository.GetUserById(model.Id);
            if (user == null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.UserDoesNotExist);
            }

            user.Email = model.Email;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Role = model.Role;
            user.UpdatedAt = DateTime.UtcNow;

            user.UpdatedBy = GetCurrentUserId();
            user.UpdatedByUser = GetCurrentUser();

            _repository.UpdateUser(user);
            _unitOfWork.SaveChanges();
        }

         public string GeneratePasswordResetToken(string email)
        {
            var user = _repository.GetUserByEmail(email);
            if (user == null)
            {
                // To prevent email enumeration, we do not reveal that the user does not exist.
                return null;
            }

            var token = Guid.NewGuid().ToString("N");
            var passwordResetToken = new PasswordResetToken
            {
                UserEmail = user.Email,
                Token = token,
                ExpirationDate = DateTime.UtcNow.AddHours(1), // Token is valid for 1 hour
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CreatedBy = user.Id,
                UpdatedBy = user.Id,
                CreatedByUser = user,
                UpdatedByUser = user
            };

            _context.PasswordResetTokens.Add(passwordResetToken);
            _unitOfWork.SaveChanges();

            return token;
        }

         public bool ResetPassword(string token, string newPassword)
        {
            var passwordResetToken = _context.PasswordResetTokens
                .FirstOrDefault(t => t.Token == token);

            if (passwordResetToken == null || passwordResetToken.ExpirationDate < DateTime.UtcNow)
            {
                return false; // Token is invalid or expired
            }

            var user = _repository.GetUserByEmail(passwordResetToken.UserEmail);
            if (user == null)
            {
                return false; // Should not happen if data integrity is maintained
            }

            user.Password = PasswordManager.HashPassword(newPassword);
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdatedBy = user.Id;
            user.UpdatedByUser = user;

            _repository.UpdateUser(user);
            
            _unitOfWork.SaveChanges();

            return true;
        }


        #endregion

        #region Delete

        public void DeleteUser(int id)
        {
            var user = _repository.GetUserById(id);
            if (user == null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.UserDoesNotExist);
            }
            _repository.DeleteUser(user, GetCurrentUserId());
            _unitOfWork.SaveChanges();
        }
        
        #endregion
    }
}
