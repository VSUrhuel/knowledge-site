using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Lurnyx.Resources.Constants;
using Lurnyx.Resources.Helpers;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.Interfaces.Users;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace Lurnyx.Services.Services
{
    /// <summary>
    /// Service for managing Trainings, aligned with the generic repository pattern.
    /// </summary>
    public class TrainingService : ITrainingService
    {
        #region Fields and Constructor
        private readonly ITrainingRepository _repository;
        private readonly ITrainingCategoryRepository _trainingCategoryRepository;
        private readonly ITopicRepository _topicRepository;
        private readonly IFileStorageService _fileStorageService;
        private readonly ITrainingRatingService _trainingRatingService;
        private readonly IUserTrainingProgressService _userTrainingProgressService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly int _currentUserId;

        public TrainingService(
            ITrainingRepository repository,
            ITrainingCategoryRepository trainingCategoryRepository,
            IFileStorageService fileStorageService,
            ITopicRepository topicRepository,
            ITrainingRatingService trainingRatingService,
            IUserTrainingProgressService userTrainingProgressService,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor
            )
        {
            _repository = repository;
            _trainingCategoryRepository = trainingCategoryRepository;
            _topicRepository = topicRepository;
            _fileStorageService = fileStorageService;
            _trainingRatingService = trainingRatingService;
            _userTrainingProgressService = userTrainingProgressService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _currentUserId = GetCurrentUserId(httpContextAccessor);
        }
        #endregion

        #region Helpers
        private void EnsureUserIsAuthenticated()
        {
            if (_currentUserId == 0)
            {
                throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            }
        }

        private static int GetCurrentUserId(IHttpContextAccessor httpContextAccessor)
        {
            var userIdClaim = httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                return 0; 
            }
            return currentUserId;
        }
        #endregion

        #region Create
        /// <inheritdoc/>
        public async Task AddTrainingAsync(TrainingDto model)
        {
            EnsureUserIsAuthenticated();

            var searchTitle = model.Title.ToUpper();
            if (await _repository.ExistsAsync(t => t.Title.ToUpper() == searchTitle))
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingDoesExist);
            }

            var training = _mapper.Map<Training>(model);

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(
                    model.ImageFile,
                    Enums.FolderName.TrainingCoverImages.GetDescription());
                training.CoverImageUrl = imageUrl;
            }

            await _repository.AddAsync(training, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        
        #endregion

        #region Read
        /// <inheritdoc/>
        public async Task<PaginatedList<TrainingDto>> GetPaginatedTrainingsAsync(int pageNumber, int pageSize, string searchQuery, int? categoryId, int? rating)
        {
            var paginatedData = await _repository.GetPaginatedAndFilteredWithDetailsAsync(pageNumber, pageSize, searchQuery, categoryId, rating);
            var viewModels = _mapper.Map<List<TrainingDto>>(paginatedData.Items);
            foreach (var viewModel in viewModels)
            {
                var ratingSummary = await _trainingRatingService.GetRatingSummaryForTrainingAsync(viewModel.Id);
                viewModel.AverageRating = ratingSummary.AverageRating;
                viewModel.RatingCount = ratingSummary.RatingCount;
                viewModel.UserRating = ratingSummary.UserRating;
                var ratingProgress =  await _userTrainingProgressService.GetTrainingProgressAsync(_currentUserId, viewModel.Id);
                if(ratingProgress != null)
                {
                    viewModel.UserTrainingProgress = ratingProgress;
                }
            }
            return new PaginatedList<TrainingDto>(viewModels, paginatedData.TotalCount, paginatedData.PageNumber, pageSize);
        }

        /// <inheritdoc/>
        public async Task<TrainingDto> GetTrainingByIdAsync(int id)
        {
            var training = await _repository.GetByIdWithDetailsAsync(id);
            var viewModel = _mapper.Map<TrainingDto>(training);

            var ratingSummary = await _trainingRatingService.GetRatingSummaryForTrainingAsync(id);

            viewModel.AverageRating = ratingSummary.AverageRating;
            viewModel.RatingCount = ratingSummary.RatingCount;
            viewModel.UserRating = ratingSummary.UserRating;
            viewModel.UserTrainingProgress = await _userTrainingProgressService.GetTrainingProgressAsync(_currentUserId, viewModel.Id);
            viewModel.CategoryList = _mapper.Map<List<TrainingCategoryDto>>(await _trainingCategoryRepository.GetAllAsync());

            return viewModel;
        }

        /// <inheritdoc/>
        public async Task<TrainingDto> GetCreateViewModelAsync()
        {
            var categories = await _trainingCategoryRepository.GetAllAsync();
            return new TrainingDto
            {
                CategoryList = _mapper.Map<List<TrainingCategoryDto>>(categories)
            };
        }

        /// <inheritdoc/>
        public async Task<SelectList> GetTrainingCategoriesAsSelectListAsync(int? selectedId = null)
        {
            var categories = await _trainingCategoryRepository.GetAllAsync();
            return new SelectList(categories, "Id", "Name", selectedId);
        }
        
        /// <inheritdoc/>
        public async Task<SelectList> GetTrainingsAsSelectListAsync(int? selectedId = null)
        {
            var trainings = await _repository.GetAllAsync();
            return new SelectList(trainings, "Id", "Title", selectedId);
        }

        #endregion

        #region Update
        /// <inheritdoc/>
        public async Task UpdateTrainingAsync(TrainingDto model)
        {
            EnsureUserIsAuthenticated();
            var training = await _repository.GetByIdAsync(model.Id);
            var oldImageUrl = training.CoverImageUrl;

            // Map model properties to the entity
            _mapper.Map(model, training);

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var newImageUrl = await _fileStorageService.UploadImageAsync(
                    model.ImageFile,
                    Enums.FolderName.TrainingCoverImages.GetDescription());
                training.CoverImageUrl = newImageUrl;
            }

            _repository.Update(training, _currentUserId);
            await _unitOfWork.SaveChangesAsync();

            if (!string.IsNullOrEmpty(oldImageUrl) && oldImageUrl != training.CoverImageUrl)
            {
                await _fileStorageService.DeleteImageAsync(oldImageUrl);
            }
        }

        /// <inheritdoc/>
        public async Task IncrementViewCountAsync(int trainingId)
        {
            EnsureUserIsAuthenticated();
            await _repository.IncrementViewCountAsync(trainingId, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Delete
        /// <inheritdoc/>
        public async Task DeleteTrainingAsync(int id)
        {
            EnsureUserIsAuthenticated();
            var training = await _repository.GetByIdWithDetailsAsync(id);

            if (training == null) return;

            var imageUrlToDelete = training.CoverImageUrl;

            // Cascade soft-delete to topics
            if (training.Topics != null && training.Topics.Any())
            {
                foreach (var topic in training.Topics.ToList())
                {
                    await _topicRepository.DeleteAsync(topic.Id, _currentUserId);
                }
            }

            await _repository.DeleteAsync(id, _currentUserId);
            await _unitOfWork.SaveChangesAsync();

            if (!string.IsNullOrEmpty(imageUrlToDelete))
            {
                await _fileStorageService.DeleteImageAsync(imageUrlToDelete);
            }
        }
        #endregion
    }
}