using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Lurnyx.Resources.Constants;
using Lurnyx.Resources.Helpers;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Lurnyx.Services.Services
{
    public class TrainingService : ITrainingService
    {
        #region Fields and Constructor
        private readonly ITrainingRepository _repository;
        private readonly ITrainingCategoryRepository _trainingCategoryRepository;
        private readonly ITopicRepository _topicRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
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
            _httpContextAccessor = httpContextAccessor;
            _fileStorageService = fileStorageService;
            _currentUserId = GetCurrentUserId();
        }
        #endregion

        #region Create
        public async Task AddTrainingAsync(TrainingViewModel model)
        {
            if (await _repository.TrainingExistsAsync(model.Title))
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

            training.CreatedAt = DateTime.UtcNow;
            training.UpdatedAt = DateTime.UtcNow;
            training.CreatedBy = _currentUserId;
            training.UpdatedBy = _currentUserId;

            await _repository.AddTrainingAsync(training);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Read
        public async Task<List<TrainingViewModel>> GetAllTrainingsAsync()
        {
            var trainings = await _repository.GetTrainingsWithDetails().ToListAsync();
            var viewModels = _mapper.Map<List<TrainingViewModel>>(trainings);

            foreach (var vm in viewModels)
            {
                var sourceTraining = trainings.First(t => t.Id == vm.Id);
                if (sourceTraining.Ratings != null && sourceTraining.Ratings.Any())
                {
                    vm.AverageRating = sourceTraining.Ratings.Average(r => r.Rating);
                    vm.RatingCount = sourceTraining.Ratings.Count;
                }
            }

            return viewModels;
        }

        public async Task<TrainingViewModel> GetTrainingByIdAsync(int id)
        {
            var training = await _repository.GetTrainingByIdWithDetailsAsync(id);
            var viewModel = _mapper.Map<TrainingViewModel>(training);

            if (training.Ratings != null && training.Ratings.Any())
            {
                viewModel.AverageRating = training.Ratings.Average(r => r.Rating);
                viewModel.RatingCount = training.Ratings.Count;
            }

            // Note: Assuming GetTrainingCategories() returns IQueryable
            var categories = await _trainingCategoryRepository.GetTrainingCategories().ToListAsync();
            viewModel.CategoryList = _mapper.Map<List<TrainingCategoryViewModel>>(categories);
            return viewModel;
        }

        public async Task<TrainingViewModel> GetCreateViewModelAsync()
        {
            // Note: Assuming GetTrainingCategories() returns IQueryable
            var categories = await _trainingCategoryRepository.GetTrainingCategories().ToListAsync();
            return new TrainingViewModel
            {
                CategoryList = _mapper.Map<List<TrainingCategoryViewModel>>(categories)
            };
        }

        #endregion

        #region Update
        public async Task UpdateTrainingAsync(TrainingViewModel model)
        {
            var training = await _repository.GetTrainingByIdAsync(model.Id);

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(
                    model.ImageFile,
                    Enums.FolderName.TrainingCoverImages.GetDescription());
                training.CoverImageUrl = imageUrl;
            }
            
            _mapper.Map(model, training);
            training.UpdatedAt = DateTime.UtcNow;
            training.UpdatedBy = _currentUserId;

            _repository.UpdateTraining(training);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task IncrementViewCountAsync(int trainingId)
        {
            await _repository.IncrementViewCountAsync(trainingId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Delete
        public async Task DeleteTrainingAsync(int id)
        {
            var training = await _repository.GetTrainingByIdWithDetailsAsync(id);

            if (training.Topics != null && training.Topics.Any())
            {
                foreach (var topic in training.Topics.ToList())
                {
                    // Note: Assuming ITopicRepository has an async DeleteTopicAsync method
                    await _topicRepository.DeleteTopicAsync(topic.Id, _currentUserId);
                }
            }

            await _repository.DeleteTrainingAsync(id, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Helpers
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            }
            return currentUserId;
        }
        #endregion
    }
}
