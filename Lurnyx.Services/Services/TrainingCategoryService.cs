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
    public class TrainingCategoryService : ITrainingCategoryService
    {
        #region Fields and Constructor
        private readonly ITrainingCategoryRepository _repository;
        private readonly ITrainingRepository _trainingRepository;
        private readonly IUserService _userService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IFileStorageService _fileStorageService;
        private readonly int _currentUserId;

        public TrainingCategoryService(
            ITrainingCategoryRepository repository,
            ITrainingRepository trainingRepository,
            IUserService userService,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IFileStorageService fileStorageService)
        {
            _repository = repository;
            _trainingRepository = trainingRepository;
            _userService = userService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _fileStorageService = fileStorageService;
            _currentUserId = GetCurrentUserId();
        }
        #endregion

        #region Helpers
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
        #endregion

        #region Create
        public async Task AddTrainingCategory(TrainingCategoryViewModel model)
        {
            if (_repository.TrainingCategoryExists(model.Name))
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryExist);
            }

            var trainingCategory = _mapper.Map<TrainingCategory>(model);

            // Handle file upload
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                // Pass the top-level folder name here
                var imageUrl = await _fileStorageService.UploadImageAsync(model.ImageFile, Enums.FolderName.TrainingCategoryImages.GetDescription());
                trainingCategory.CoverImageUrl = imageUrl;
            }

            trainingCategory.CreatedAt = DateTime.UtcNow;
            trainingCategory.UpdatedAt = DateTime.UtcNow;
            trainingCategory.CreatedBy = _currentUserId;
            trainingCategory.UpdatedBy = _currentUserId;

            _repository.AddTrainingCategory(trainingCategory);
            _unitOfWork.SaveChanges();
        }
        #endregion

        #region Read
        public List<TrainingCategoryViewModel> GetAllTrainingCategories()
        {
            var trainingCategories = _repository.GetTrainingCategories().ToList();
            var trainingCategoryViewModels = new List<TrainingCategoryViewModel>();

            foreach (var trainingCategory in trainingCategories)
            {
                var viewModel = _mapper.Map<TrainingCategoryViewModel>(trainingCategory);
                var trainings = _trainingRepository.GetTrainingsWithDetails()
                    .Where(t => t.TrainingCategoryId == viewModel.Id)
                    .ToList();

                viewModel.Trainings = _mapper.Map<List<TrainingViewModel>>(trainings);
                viewModel.TrainingCount = viewModel.Trainings.Count;
                viewModel.TopicCount = trainings.Sum(t => t.Topics.Count);
                trainingCategoryViewModels.Add(viewModel);
            }

            return trainingCategoryViewModels;
        }

        public TrainingCategoryViewModel GetTrainingCategoryById(int id)
        {
            var trainingCategory = _repository.GetTrainingCategoryById(id);
            if (trainingCategory.DeletedAt != null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }

            var viewModel = _mapper.Map<TrainingCategoryViewModel>(trainingCategory);
            var trainings = _trainingRepository.GetTrainingsWithDetails()
                .Where(t => t.TrainingCategoryId == viewModel.Id)
                .ToList();

            viewModel.Trainings = _mapper.Map<List<TrainingViewModel>>(trainings);
            viewModel.TrainingCount = viewModel.Trainings.Count;
            viewModel.TopicCount = trainings.Sum(t => t.Topics.Count);

            return viewModel;
        }
        #endregion

        #region Update
        public async Task UpdateTrainingCategory(TrainingCategoryViewModel model)
        {
            var trainingCategory = _repository.GetTrainingCategoryById(model.Id);
            if (trainingCategory.DeletedAt != null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }

            // Handle file upload
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(model.ImageFile, Enums.FolderName.TrainingCategoryImages.GetDescription());
                trainingCategory.CoverImageUrl = imageUrl;
            }

            trainingCategory.Name = model.Name;
            trainingCategory.Description = model.Description;
            trainingCategory.UpdatedAt = DateTime.UtcNow;
            trainingCategory.UpdatedBy = _currentUserId;

            _repository.UpdateTrainingCategory(trainingCategory);
            _unitOfWork.SaveChanges();
        }
        #endregion

        #region Delete
        public void DeleteTrainingCategory(int id)
        {
            var trainingCategory = _repository.GetTrainingCategoryById(id);
            if (trainingCategory.DeletedAt != null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }

            var trainings = _trainingRepository.GetTrainingsWithDetails()
                .Where(t => t.TrainingCategoryId == id)
                .ToList();

            foreach (var training in trainings)
            {
                training.TrainingCategoryId = null; // Unlink the training from the category
                training.UpdatedAt = DateTime.UtcNow;
                training.UpdatedBy = _currentUserId;
                _trainingRepository.UpdateTraining(training);
            }

            _repository.DeleteTrainingCategory(id, _currentUserId);
            _unitOfWork.SaveChanges();
        }
        #endregion
    }
}