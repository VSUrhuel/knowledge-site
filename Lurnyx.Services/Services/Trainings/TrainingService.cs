using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Lurnyx.Resources.Constants;
using Lurnyx.Resources.Helpers;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;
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
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileStorageService _fileStorageService;
        private readonly int _currentUserId;

        public TrainingService(
            ITrainingRepository repository,
            ITrainingCategoryRepository trainingCategoryRepository,
            ITopicRepository topicRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IFileStorageService fileStorageService)
        {
            _repository = repository;
            _trainingCategoryRepository = trainingCategoryRepository;
            _topicRepository = topicRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _fileStorageService = fileStorageService;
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
                return 0; // Return 0 if not authenticated, will be caught by EnsureUserIsAuthenticated
            }
            return currentUserId;
        }

        private void UserRatingUpdate(TrainingViewModel viewModel, Training training)
        {
            if (training.Ratings != null && training.Ratings.Any())
            {
                viewModel.AverageRating = training.Ratings.Average(r => r.Rating);
                viewModel.RatingCount = training.Ratings.Count;

                // Check if the current user has rated this training
                var userRating = training.Ratings.FirstOrDefault(r => r.CreatedBy == _currentUserId);
                if (userRating != null)
                {
                    viewModel.UserRating = _mapper.Map<TrainingRatingViewModel>(userRating);
                    viewModel.UserRating.HasExistingRating = true;
                }
                else
                {
                    viewModel.UserRating = new TrainingRatingViewModel
                    {
                        HasExistingRating = false,
                        TrainingId = training.Id
                    };
                }
            }
            else
            {
                viewModel.UserRating = new TrainingRatingViewModel
                {
                    HasExistingRating = false,
                    TrainingId = training.Id
                };
            }
        }
        #endregion

        #region Create
        public async Task AddTrainingAsync(TrainingViewModel model)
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

            // The repository now handles all audit properties.
            await _repository.AddAsync(training, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Read
        public async Task<PaginatedList<TrainingViewModel>> GetPaginatedTrainingsAsync(int pageNumber, int pageSize)
        {
            // Call the repository method that performs pagination at the database level.
            // Pass null for filters as we want all trainings for the admin panel.
            var paginatedData = await _repository.GetPaginatedAndFilteredWithDetailsAsync(pageNumber, pageSize, null, null, null);

            // Map the entity list to a view model list.
            var viewModels = _mapper.Map<List<TrainingViewModel>>(paginatedData.Items);

            // Create a new PaginatedList of the view model type.
            return new PaginatedList<TrainingViewModel>(viewModels, paginatedData.TotalCount, paginatedData.PageNumber, pageSize);
        }
        
        public async Task<List<TrainingViewModel>> GetAllTrainingsAsync()
        {
            var trainings = await _repository.GetAllWithDetailsAsync();
            var viewModels = _mapper.Map<List<TrainingViewModel>>(trainings);

            foreach (var vm in viewModels)
            {
                var sourceTraining = trainings.First(t => t.Id == vm.Id);
                UserRatingUpdate(vm, sourceTraining);
            }

            return viewModels;
        }

        public async Task<TrainingViewModel> GetTrainingByIdAsync(int id)
        {
            var training = await _repository.GetByIdWithDetailsAsync(id);
            var viewModel = _mapper.Map<TrainingViewModel>(training);

            UserRatingUpdate(viewModel, training);

            var categories = await _trainingCategoryRepository.GetAllAsync();
            viewModel.CategoryList = _mapper.Map<List<TrainingCategoryViewModel>>(categories);
            return viewModel;
        }

        public async Task<TrainingViewModel> GetCreateViewModelAsync()
        {
            var categories = await _trainingCategoryRepository.GetAllAsync();
            return new TrainingViewModel
            {
                CategoryList = _mapper.Map<List<TrainingCategoryViewModel>>(categories)
            };
        }

        #endregion

        #region Update
        public async Task UpdateTrainingAsync(TrainingViewModel model)
        {
            EnsureUserIsAuthenticated();
            var training = await _repository.GetByIdAsync(model.Id);

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(
                    model.ImageFile,
                    Enums.FolderName.TrainingCoverImages.GetDescription());
                training.CoverImageUrl = imageUrl;
            }
            
            _mapper.Map(model, training);
            
            // The repository now handles all audit properties.
            _repository.Update(training, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task IncrementViewCountAsync(int trainingId)
        {
            EnsureUserIsAuthenticated();
            // The repository method now handles the update and audit fields
            await _repository.IncrementViewCountAsync(trainingId, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Delete
        public async Task DeleteTrainingAsync(int id)
        {
            EnsureUserIsAuthenticated();
            var training = await _repository.GetByIdWithDetailsAsync(id);

            // Cascade delete to topics
            if (training.Topics != null && training.Topics.Any())
            {
                foreach (var topic in training.Topics.ToList())
                {
                    // The repository's DeleteAsync handles the soft delete and audit fields.
                    await _topicRepository.DeleteAsync(topic.Id, _currentUserId);
                }
            }

            // The repository's DeleteAsync handles the soft delete and audit fields.
            await _repository.DeleteAsync(id, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion
    }
}
