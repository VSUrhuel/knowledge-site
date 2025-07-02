using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Lurnyx.Resources.Constants;
using Lurnyx.Resources.Helpers;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;

namespace Lurnyx.Services.Services
{
    /// <summary>
    /// Service for managing Training Categories.
    /// Implements asynchronous operations and leverages the generic repository pattern.
    /// </summary>
    public class TrainingCategoryService : ITrainingCategoryService
    {
        #region Fields and Constructor
        private readonly ITrainingCategoryRepository _repository;
        private readonly ITrainingRepository _trainingRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileStorageService _fileStorageService;
        private readonly int _currentUserId;

        public TrainingCategoryService(
            ITrainingCategoryRepository repository,
            ITrainingRepository trainingRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IFileStorageService fileStorageService)
        {
            _repository = repository;
            _trainingRepository = trainingRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _fileStorageService = fileStorageService;

            var userIdClaim = httpContextAccessor.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                _currentUserId = 0;
            }
            else
            {
                _currentUserId = currentUserId;
            }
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
        #endregion

        #region Create
        public async Task AddTrainingCategoryAsync(TrainingCategoryViewModel model)
        {
            EnsureUserIsAuthenticated();

            // Use the generic ExistsAsync with a specific predicate.
            var searchName = model.Name.ToUpper();
            if (await _repository.ExistsAsync(tc => tc.Name.ToUpper() == searchName))
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryExist);
            }

            var trainingCategory = _mapper.Map<TrainingCategory>(model);

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(model.ImageFile, Enums.FolderName.TrainingCategoryImages.GetDescription());
                trainingCategory.CoverImageUrl = imageUrl;
            }

            // The repository now handles all audit properties.
            await _repository.AddAsync(trainingCategory, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Read
        public async Task<PaginatedList<TrainingCategoryViewModel>> GetPaginatedTrainingCategoriesAsync(int pageNumber, int pageSize)
        {
            // 1. Get the paginated data from the repository.
            var paginatedData = await _repository.GetPaginatedWithDetailsAsync(pageNumber, pageSize);

            // 2. Map the entity list to a view model list.
            var viewModels = _mapper.Map<List<TrainingCategoryViewModel>>(paginatedData.Items);

            // 3. Calculate counts for each view model.
            foreach (var vm in viewModels)
            {
                var originalCategory = paginatedData.Items.First(c => c.Id == vm.Id);
                vm.TrainingCount = originalCategory.Trainings?.Count ?? 0;
                vm.TopicCount = originalCategory.Trainings?.Sum(t => t.Topics?.Count ?? 0) ?? 0;
            }

            // 4. Create a new PaginatedList of the view model type.
            return new PaginatedList<TrainingCategoryViewModel>(viewModels, paginatedData.TotalCount, paginatedData.PageNumber, pageSize);
        }
        
        public async Task<List<TrainingCategoryViewModel>> GetAllTrainingCategoriesAsync()
        {
            var trainingCategories = await _repository.GetAllWithDetailsAsync();
            var viewModels = _mapper.Map<List<TrainingCategoryViewModel>>(trainingCategories);

            foreach (var vm in viewModels)
            {
                var originalCategory = trainingCategories.First(c => c.Id == vm.Id);
                vm.TrainingCount = originalCategory.Trainings?.Count ?? 0;
                vm.TopicCount = originalCategory.Trainings?.Sum(t => t.Topics?.Count ?? 0) ?? 0;
            }

            return viewModels;
        }

        public async Task<TrainingCategoryViewModel> GetTrainingCategoryByIdAsync(int id)
        {
            var trainingCategory = await _repository.GetByIdWithDetailsAsync(id);
            var viewModel = _mapper.Map<TrainingCategoryViewModel>(trainingCategory);

            viewModel.TrainingCount = trainingCategory.Trainings?.Count ?? 0;
            viewModel.TopicCount = trainingCategory.Trainings?.Sum(t => t.Topics?.Count ?? 0) ?? 0;

            return viewModel;
        }
        #endregion

        #region Update
        public async Task UpdateTrainingCategoryAsync(TrainingCategoryViewModel model)
        {
            EnsureUserIsAuthenticated();
            var trainingCategory = await _repository.GetByIdAsync(model.Id);

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(model.ImageFile, Enums.FolderName.TrainingCategoryImages.GetDescription());
                trainingCategory.CoverImageUrl = imageUrl;
            }

            _mapper.Map(model, trainingCategory);

            _repository.Update(trainingCategory, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Delete
        public async Task DeleteTrainingCategoryAsync(int id)
        {
            EnsureUserIsAuthenticated();
            var trainingCategory = await _repository.GetByIdWithDetailsAsync(id);

            // Unlink all trainings from this category.
            foreach (var training in trainingCategory.Trainings)
            {
                training.TrainingCategoryId = null;
                // IMPORTANT: The training categroy was also assigned to NULL, to ensure that it will be unlink. Without this, the training category is only soft deleted, not unlink fully.
                training.TrainingCategory = null;
                // The repository's Update method will handle the audit fields.
                _trainingRepository.Update(training, _currentUserId);
            }

            // The repository's DeleteAsync handles the soft delete and audit fields.
            await _repository.DeleteAsync(id, _currentUserId);
            
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion
    }
}
