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
    /// Service for managing Topics, aligned with the generic repository pattern.
    /// </summary>
    public class TopicService : ITopicService
    {
        #region Fields and Constructor
        private readonly ITopicRepository _topicRepository;
        private readonly ITrainingRepository _trainingRepository;
        private readonly IResourceMaterialRepository _resourceMaterialRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorageService _fileStorageService; 
        private readonly int _currentUserId;

        public TopicService(
            ITopicRepository topicRepository,
            ITrainingRepository trainingRepository,
            IResourceMaterialRepository resourceMaterialRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IFileStorageService fileStorageService) 
        {
            _topicRepository = topicRepository ?? throw new ArgumentNullException(nameof(topicRepository));
            _trainingRepository = trainingRepository ?? throw new ArgumentNullException(nameof(trainingRepository));
            _resourceMaterialRepository = resourceMaterialRepository ?? throw new ArgumentNullException(nameof(resourceMaterialRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _fileStorageService = fileStorageService; // ADDED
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
                return 0; // Will be caught by EnsureUserIsAuthenticated
            }
            return currentUserId;
        }
        #endregion

        #region Create
        public async Task AddTopicAsync(TopicViewModel model)
        {
            EnsureUserIsAuthenticated();

            if (await TopicExistsAsync(model.Title, model.TrainingId))
            {
                throw new InvalidDataException(Resources.Messages.Errors.TopicExist);
            }

            var topic = _mapper.Map<Topic>(model);
            
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(model.ImageFile, Enums.FolderName.TopicCoverImages.GetDescription());
                topic.CoverImageUrl = imageUrl;
            }

            await _topicRepository.AddAsync(topic, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Read
        public async Task<PaginatedList<TopicViewModel>> GetPaginatedTopicsAsync(int pageNumber, int pageSize)
        {
            var paginatedData = await _topicRepository.GetPaginatedWithDetailsAsync(pageNumber, pageSize);
            var viewModels = _mapper.Map<List<TopicViewModel>>(paginatedData.Items);
            return new PaginatedList<TopicViewModel>(viewModels, paginatedData.TotalCount, paginatedData.PageNumber, pageSize);
        }

        public async Task<TopicViewModel> GetTopicByIdAsync(int id)
        {
            var topic = await _topicRepository.GetByIdWithDetailsAsync(id);
            var vm = _mapper.Map<TopicViewModel>(topic);

            var trainings = await _trainingRepository.GetAllAsync();
            vm.TrainingList = _mapper.Map<List<TrainingViewModel>>(trainings);

            return vm;
        }

        public async Task<List<TopicViewModel>> GetAllTopicsAsync()
        {
            var topics = await _topicRepository.GetAllWithDetailsAsync();
            return _mapper.Map<List<TopicViewModel>>(topics);
        }
        
        public async Task<List<TopicViewModel>> GetTopicsByTrainingIdAsync(int trainingId)
        {
            var topics = await _topicRepository.GetAllWithDetailsAsync();
            var filteredTopics = topics.Where(t => t.TrainingId == trainingId).ToList();
            
            return _mapper.Map<List<TopicViewModel>>(filteredTopics);
        }

        public async Task<TopicViewModel> GetCreateViewModelAsync(int trainingId)
        {
            var allTrainings = await _trainingRepository.GetAllAsync();
            var trainingList = _mapper.Map<List<TrainingViewModel>>(allTrainings);

            var viewModel = new TopicViewModel
            {
                TrainingList = trainingList,
                TrainingId = trainingId
            };

            if (trainingId > 0)
            {
                var selectedTraining = allTrainings.FirstOrDefault(t => t.Id == trainingId);
                viewModel.Training = _mapper.Map<TrainingViewModel>(selectedTraining);
            }
            
            return viewModel;
        }

        public async Task<bool> TopicExistsAsync(string title, int trainingId)
        {
            var searchTitle = title.ToUpper();
            return await _topicRepository.ExistsAsync(t => t.Title.ToUpper() == searchTitle && t.TrainingId == trainingId);
        }
        #endregion

        #region Update
        public async Task UpdateTopicAsync(TopicViewModel model)
        {
            EnsureUserIsAuthenticated();
            var topic = await _topicRepository.GetByIdAsync(model.Id);

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(model.ImageFile, Enums.FolderName.TopicCoverImages.GetDescription());
                topic.CoverImageUrl = imageUrl;
            }

            _mapper.Map(model, topic);

            _topicRepository.Update(topic, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }

         public async Task IncrementViewCountAsync(int topicId)
        {
            EnsureUserIsAuthenticated();
            await _topicRepository.IncrementViewCountAsync(topicId, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Delete
        public async Task DeleteTopicAsync(int id)
        {
            EnsureUserIsAuthenticated();
            var topic = await _topicRepository.GetByIdWithDetailsAsync(id);

            if (topic.ResourceMaterials != null && topic.ResourceMaterials.Any())
            {
                foreach (var material in topic.ResourceMaterials.ToList())
                {
                    await _resourceMaterialRepository.DeleteAsync(material.Id, _currentUserId);
                }
            }

            await _topicRepository.DeleteAsync(id, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion
    }
}
