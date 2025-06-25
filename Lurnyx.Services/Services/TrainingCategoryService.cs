using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Training;
using Lurnyx.Data.Models;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;

namespace Lurnyx.Services.Services
{
    public class TrainingCategoryService : ITrainingCategoryService
    {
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
                // Use a bucket name like 'training-category-images'.
                // Ensure this bucket exists in your Supabase project.
                var imageUrl = await _fileStorageService.UploadImageAsync(model.ImageFile, "training-category-images");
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
            List<TrainingCategoryViewModel> trainingCategoryViewModels = new List<TrainingCategoryViewModel>();
            foreach (var trainingCategory in trainingCategories)
            {
                var trainingCategoryViewModel = _mapper.Map<TrainingCategoryViewModel>(trainingCategory);
                var trainings = _trainingRepository.GetTrainings()
                .Where(t => t.TrainingCategoryId == trainingCategoryViewModel.Id)
                .ToList();

                trainingCategoryViewModel.Trainings = _mapper.Map<List<TrainingViewModel>>(trainings);
                trainingCategoryViewModel.TrainingCount = trainingCategoryViewModel.Trainings.Count;

                trainingCategoryViewModels.Add(trainingCategoryViewModel);
            }
            return trainingCategoryViewModels;
        }

        public TrainingCategoryViewModel GetTrainingCategoryById(int id)
        {
            var trainingCategory = _repository.GetTrainingCategoryById(id);
            if (trainingCategory.DeletedAt != null)
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }

            var trainingCategoryViewModel = _mapper.Map<TrainingCategoryViewModel>(trainingCategory);
            var trainings = _trainingRepository.GetTrainings()
                .Where(t => t.TrainingCategoryId == trainingCategoryViewModel.Id)
                .ToList();

            trainingCategoryViewModel.Trainings = _mapper.Map<List<TrainingViewModel>>(trainings);
            trainingCategoryViewModel.TrainingCount = trainingCategoryViewModel.Trainings.Count;

            return trainingCategoryViewModel;
        }
        #endregion

        #region Update
        public async Task UpdateTrainingCategory(TrainingCategoryViewModel model)
        {
            var trainingCategory = _repository.GetTrainingCategoryById(model.Id);
            if (trainingCategory.DeletedAt != null)
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }

            // Handle file upload
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(model.ImageFile, "training-category-images");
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
                throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }
            _repository.DeleteTrainingCategory(id, _currentUserId);
            _unitOfWork.SaveChanges();
        }
        #endregion
    }
}