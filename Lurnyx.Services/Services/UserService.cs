using AutoMapper;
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
        private readonly int _currentUserId;
        private readonly User _currentUser;

        public UserService(IUserRepository repository, IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _currentUser = GetCurrentUser();
            _currentUserId = GetCurrentUserId();
        }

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

        public void RegisterUser(UserViewModel model)
        {
            if (_repository.UserExists(model.Email))
            {
                // Using the specific error message from the resource file
                throw new InvalidDataException(Resources.Messages.Errors.UserExists);
            }

            var user = _mapper.Map<User>(model);

            user.Password = PasswordManager.HashPassword(model.Password);

            user.CreatedAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;

            // 1. Add the user to the context (this does NOT save to the DB yet)
            _repository.AddUser(user);

            // 2. Save changes for the first time.
            // After this line executes, EF Core populates our 'user' object with the ID from the database.
            _unitOfWork.SaveChanges();

            // 3. Now that user.Id has a value, set the audit fields.
            user.CreatedBy = user.Id;
            user.UpdatedBy = user.Id;
            user.UpdatedByUser = _currentUser;

            // 4. Save changes a second time to persist the updated audit fields.
            _unitOfWork.SaveChanges();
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
            if(user == null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.UserDoesNotExist);
            }
            return _mapper.Map<UserViewModel>(user);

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

            user.CreatedBy = _currentUserId;
            user.UpdatedBy = _currentUserId;
            user.UpdatedByUser = _currentUser;

            _repository.AddUser(user);
            _unitOfWork.SaveChanges();
        }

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
            user.UpdatedBy = _currentUserId;
            user.UpdatedByUser = _currentUser;

            _repository.UpdateUser(user);
            _unitOfWork.SaveChanges();
        }
        
        public void DeleteUser(int id)
        {
            var user = _repository.GetUserById(id);
            if (user == null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.UserDoesNotExist);
            }
            _repository.DeleteUser(user, _currentUserId);
            _unitOfWork.SaveChanges();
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
    }

   
}
