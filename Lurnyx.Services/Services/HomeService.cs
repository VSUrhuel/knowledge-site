using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Interfaces.Users;
using Lurnyx.Data.Models;
using Lurnyx.Resources.Constants;
using Lurnyx.Resources.Helpers;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Models;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Lurnyx.Services.Services
{
    /// <summary>
    /// Service for handling public-facing queries, such as the main training catalog.
    /// </summary>
    public class HomeService : IHomeService
    {
        #region Fields and Constructor
        private readonly ITrainingRepository _trainingRepository;
        private readonly ITrainingRatingRepository _trainingRatingRepository;
        private readonly ITrainingCategoryRepository _categoryRepository;
        private readonly IUserRepository _userRepository;
        private readonly IFileStorageService _fileStorageService;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _uniitOfWork;
        private readonly int _currentUserId;

        public HomeService(
            ITrainingRepository trainingRepository,
            ITrainingRatingRepository trainingRatingRepository,
            ITrainingCategoryRepository categoryRepository,
            IUserRepository userRepository,
            IFileStorageService fileStorageService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uniitOfWork,
            IMapper mapper)
        {
            _trainingRepository = trainingRepository ?? throw new ArgumentNullException(nameof(trainingRepository));
            _trainingRatingRepository = trainingRatingRepository ?? throw new ArgumentNullException(nameof(trainingRatingRepository));
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _fileStorageService = fileStorageService ?? throw new ArgumentNullException(nameof(fileStorageService));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _uniitOfWork = uniitOfWork ?? throw new ArgumentNullException(nameof(uniitOfWork));
            _httpContextAccessor = httpContextAccessor;
            _currentUserId = GetCurrentUserId(_httpContextAccessor);
        }
        #endregion

        #region Helper
        private static int GetCurrentUserId(IHttpContextAccessor httpContextAccessor)
        {
            var userIdClaim = httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                return 0; // Return 0 if not authenticated, will be caught by EnsureUserIsAuthenticated
            }
            return currentUserId;
        }
        #endregion

        #region Read
        /// <summary>
        /// Gets a paginated and filtered list of trainings for display on the home page.
        /// All filtering and pagination is performed efficiently at the database level.
        /// </summary>
        public async Task<PaginationTrainingsViewModel> GetPaginatedTrainingsAsync(
            int pageNumber, int pageSize, string searchQuery, string ratingFilter, string categoryFilter)
        {
            // 1. Directly call the efficient, database-side filtering and pagination method.
            var paginatedTrainings = await _trainingRepository.GetPaginatedAndFilteredWithDetailsAsync(
                pageNumber, pageSize, searchQuery, ratingFilter, categoryFilter);

            // 2. Manually map the paginated list's contents to the view model type.
            var trainingViewModels = _mapper.Map<List<TrainingViewModel>>(paginatedTrainings.Items);
            var paginatedViewModels = new PaginatedList<TrainingViewModel>(
                trainingViewModels,
                paginatedTrainings.TotalCount,
                paginatedTrainings.PageNumber,
                pageSize);

            // 3. Get all categories for the filter dropdown.
            var allCategories = await _categoryRepository.GetAllAsync();

            // 4. Assemble the final view model to be sent to the UI.
            var viewModel = new PaginationTrainingsViewModel
            {
                Trainings = paginatedViewModels,
                AllCategories = _mapper.Map<List<TrainingCategoryViewModel>>(allCategories),
                CurrentSearchQuery = searchQuery,
                CurrentRatingFilter = ratingFilter,
                CurrentCategoryFilter = categoryFilter
            };

            return viewModel;
        }

        /// <summary>
        /// Gets a paginated and filtered list of ratings for display on the ratings page.
        ///  All filtering and pagination is performed efficiently at the database level.
        /// </summary>
        public async Task<PaginationTrainingRatingsViewModel> GetPaginatedRatingsAsync(
            int pageNumber, int pageSize, string searchQuery, string ratingFilter, string categoryFilter)
        {
            // 1. Directly call the efficient, database-side filtering and pagination method.
            var paginatedRatings = await _trainingRatingRepository.GetPaginatedAndFilteredWithDetailsAsync(
                pageNumber, pageSize, searchQuery, ratingFilter, categoryFilter, _currentUserId);

            // 2. Manually map the paginated list's contents to the view model type.
            var trainingRatingViewModels = _mapper.Map<List<TrainingRatingViewModel>>(paginatedRatings.Items);

            var paginatedViewModels = new PaginatedList<TrainingRatingViewModel>(
                trainingRatingViewModels,
                paginatedRatings.TotalCount,
                paginatedRatings.PageNumber,
                pageSize);

            // 3. Get all categories for the filter dropdown.
            var allCategories = await _categoryRepository.GetAllAsync();

            // 4. Assemble the final view model to be sent to the UI.
            var viewModel = new PaginationTrainingRatingsViewModel
            {
                TrainingRatings = paginatedViewModels,
                AllCategories = _mapper.Map<List<TrainingCategoryViewModel>>(allCategories),
                CurrentSearchQuery = searchQuery,
                CurrentRatingFilter = ratingFilter,
                CurrentCategoryFilter = categoryFilter
            };

            return viewModel;
        }

        public async Task<UserViewModel> GetCurrentUserDetailsAsync()
        {
            var user = await _userRepository.GetByIdAsync(_currentUserId);
            if (user == null)
            {
                throw new InvalidOperationException(Resources.Messages.Errors.UserDoesNotExist);
            }
            return _mapper.Map<UserViewModel>(user);
        }
        #endregion

        #region Update
        public async Task UpdateUserDetailsAsync(UserViewModel model)
        {
            // Get the existing user
            var existingUser = await _userRepository.GetByIdAsync(_currentUserId);
            if (existingUser == null)
            {
                throw new InvalidOperationException(Resources.Messages.Errors.UserDoesNotExist);
            }
            // Map the updated properties
            existingUser.FirstName = model.FirstName;
            existingUser.LastName = model.LastName;
            existingUser.Email = model.Email;

            await _uniitOfWork.SaveChangesAsync();
        }

        public async Task UpdateUserProfilePhotoAsync(UserViewModel model)
        {
            // Get the existing user
            var existingUser = await _userRepository.GetByIdAsync(model.Id);

            if (model.ImageFile != null || model.ImageFile.Length > 0)
            {
                // Upload the new image and get the URL
                var imageUrl = await _fileStorageService.UploadImageAsync(
                    model.ImageFile, Enums.FolderName.UserProfileImages.GetDescription());
                existingUser.ProfileImageUrl = imageUrl;
            }

            _userRepository.Update(existingUser, _currentUserId);
            await _uniitOfWork.SaveChangesAsync();
        }
        #endregion
    }
}
