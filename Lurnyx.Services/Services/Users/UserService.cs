using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Users;
using Lurnyx.Data.Models;
using Lurnyx.Resources.Constants;
using Lurnyx.Resources.Helpers;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.Manager;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Lurnyx.Services.Services
{
    /// <summary>
    /// Service for managing Users, aligned with the generic repository and async patterns.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IPasswordResetTokenRepository _tokenRepository;
        private readonly IFileStorageService _fileStorageService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly int _currentUserId;

        public UserService(
            IUserRepository repository,
            IPasswordResetTokenRepository tokenRepository,
            IUnitOfWork unitOfWork,
            IFileStorageService fileStorageService,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _tokenRepository = tokenRepository;
            _fileStorageService = fileStorageService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _currentUserId = GetCurrentUserId();
        }

        #region Helpers
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                return 0; // Return 0 if not authenticated
            }
            return currentUserId;
        }

        private void EnsureUserIsAuthenticated(int userId)
        {
            if (userId == 0)
            {
                throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            }
        }
        #endregion

        #region Create
        public async Task RegisterUserAsync(UserViewModel model)
        {
            if (await _repository.ExistsAsync(u => u.Email == model.Email))
            {
                throw new InvalidDataException(Resources.Messages.Errors.UserExists);
            }

            var user = _mapper.Map<User>(model);
            user.Password = PasswordManager.HashPassword(model.Password);
            
            // The repository's AddAsync will handle all audit fields.
            // For self-registration, we need to add the user first to get an ID.
            await _repository.AddAsync(user, 1); // Temporarily use 1 as creator
            await _unitOfWork.SaveChangesAsync();

            // Now update the user with their own ID as the creator.
            user.CreatedBy = user.Id;
            user.UpdatedBy = user.Id;
            _repository.Update(user, user.Id); // Pass user.Id as currentUserId
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task AddNewUserAsync(UserViewModel model)
        {
            var currentUserId = GetCurrentUserId();
            EnsureUserIsAuthenticated(currentUserId);

            if (await _repository.ExistsAsync(u => u.Email == model.Email))
            {
                throw new InvalidDataException(Resources.Messages.Errors.UserExists);
            }

            var user = _mapper.Map<User>(model);
            user.Password = PasswordManager.HashPassword("defaultpass");

            await _repository.AddAsync(user, currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }

        
        public async Task<UserViewModel> GetCurrentUserDetailsAsync()
        {
            var user = await _repository.GetByIdAsync(_currentUserId);
            if (user == null)
            {
                throw new InvalidOperationException(Resources.Messages.Errors.UserDoesNotExist);
            }
            return _mapper.Map<UserViewModel>(user);
        }
        #endregion

        #region Read
        public async Task<User> AuthenticateUserAsync(string email, string password)
        {
            var user = await _repository.GetByEmailAsync(email);
            if (user != null && PasswordManager.VerifyPassword(password, user.Password))
            {
                return _mapper.Map<User>(user);
            }
            return null;
        }

        public async Task<PaginatedList<UserViewModel>> GetPaginatedUsersAsync(int pageNumber, int pageSize)
        {
            var paginatedUsers = await _repository.GetPaginatedAsync(pageNumber, pageSize);
            var userViewModels = _mapper.Map<List<UserViewModel>>(paginatedUsers.Items);
            return new PaginatedList<UserViewModel>(userViewModels, paginatedUsers.TotalCount, paginatedUsers.PageNumber, pageSize);
        }

        public async Task<UserViewModel> GetUserByIdAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            return _mapper.Map<UserViewModel>(user);
        }

        public async Task<UserViewModel> GetUserByEmailAsync(string email)
        {
            var user = await _repository.GetByEmailAsync(email);
            return _mapper.Map<UserViewModel>(user);
        }
        #endregion

        #region Update
        public async Task UpdateUserAsync(UserViewModel model)
        {
            var currentUserId = GetCurrentUserId();
            EnsureUserIsAuthenticated(currentUserId);

            var user = await _repository.GetByIdAsync(model.Id);
            _mapper.Map(model, user);

            _repository.Update(user, currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<string> GeneratePasswordResetTokenAsync(string email)
        {
            var user = await _repository.GetByEmailAsync(email);
            if (user == null)
            {
                return string.Empty; // Do not reveal that the user does not exist.
            }

            var token = Guid.NewGuid().ToString("N");
            var passwordResetToken = new PasswordResetToken
            {
                UserEmail = user.Email,
                Token = token,
                ExpirationDate = DateTime.UtcNow.AddHours(1)
            };

            await _tokenRepository.AddAsync(passwordResetToken, user.Id);
            await _unitOfWork.SaveChangesAsync();

            return token;
        }

        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            var passwordResetToken = await _tokenRepository.GetByTokenAsync(token);
            if (passwordResetToken == null)
            {
                return false; // Token is invalid, expired, or already used.
            }

            var user = await _repository.GetByEmailAsync(passwordResetToken.UserEmail);
            if (user == null)
            {
                return false;
            }

            user.Password = PasswordManager.HashPassword(newPassword);
            _repository.Update(user, user.Id); // User is the one performing this action on their own account.

            // "Use" the token by soft-deleting it.
            await _tokenRepository.DeleteAsync(passwordResetToken.Id, user.Id);
            
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<User> UpdateUserDetailsAsync(UserViewModel model)
        {
            // Get the existing user
            var existingUser = await _repository.GetByIdAsync(_currentUserId);
            if (existingUser == null)
            {
                throw new InvalidOperationException(Resources.Messages.Errors.UserDoesNotExist);
            }
            // Map the updated properties
            existingUser.FirstName = model.FirstName;
            existingUser.LastName = model.LastName;
            existingUser.Email = model.Email;

            await _unitOfWork.SaveChangesAsync();

            return existingUser; 
        }

        public async Task<User> UpdateUserProfilePhotoAsync(UserViewModel model)
        {
            // Get the existing user
            var existingUser = await _repository.GetByIdAsync(model.Id);

            if (model.ImageFile != null || model.ImageFile.Length > 0)
            {
                // Upload the new image and get the URL
                var imageUrl = await _fileStorageService.UploadImageAsync(
                    model.ImageFile, Enums.FolderName.UserProfileImages.GetDescription());
                existingUser.ProfileImageUrl = imageUrl;
            }

            _repository.Update(existingUser, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
            
            return existingUser;
        }
        #endregion

        #region Delete
        public async Task DeleteUserAsync(int id)
        {
            var currentUserId = GetCurrentUserId();
            EnsureUserIsAuthenticated(currentUserId);

            await _repository.DeleteAsync(id, currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion
    }
}
