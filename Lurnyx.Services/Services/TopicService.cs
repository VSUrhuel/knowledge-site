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
    public class TopicService : ITopicService
    {
        #region Fields and Constructor
        private readonly ITopicRepository _topicRepository;
        private readonly ITrainingRepository _trainingRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorageService _fileStorageService;
        private readonly int _currentUserId;

        public TopicService(
            ITopicRepository topicRepository,
            ITrainingRepository trainingRepository,
            IUserRepository userRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IFileStorageService fileStorageService)
        {
            _topicRepository = topicRepository ?? throw new ArgumentNullException(nameof(topicRepository));
            _trainingRepository = trainingRepository ?? throw new ArgumentNullException(nameof(trainingRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            _fileStorageService = fileStorageService ?? throw new ArgumentNullException(nameof(fileStorageService));
            _currentUserId = GetCurrentUserId();
        }
        #endregion

        #region Private Helpers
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


        #region Create
        public async Task AddTopicAsync(TopicViewModel model)
        {
            if (await TopicExistsAsync(model.Title))
            {
                throw new InvalidDataException(Resources.Messages.Errors.TopicExist);
            }

            var topic = _mapper.Map<Topic>(model);

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(
                    model.ImageFile,
                    Enums.FolderName.TopicCoverImages.GetDescription());
                topic.CoverImageUrl = imageUrl;
            }

            topic.CreatedAt = DateTime.UtcNow;
            topic.UpdatedAt = DateTime.UtcNow;
            topic.CreatedBy = _currentUserId;
            topic.UpdatedBy = _currentUserId;

            await _topicRepository.AddTopicAsync(topic);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Read
        public async Task<TopicViewModel> GetTopicByIdAsync(int id)
        {
            var topic = await _topicRepository.GetTopicByIdWithDetailsAsync(id);
            var vm = _mapper.Map<TopicViewModel>(topic);

            vm.Training = _mapper.Map<TrainingViewModel>(topic.Training);
            vm.ResourceMaterials = _mapper.Map<List<ResourceMaterialViewModel>>(topic.ResourceMaterials);

            var trainings = await _trainingRepository.GetTrainings().ToListAsync();
            vm.TrainingList = _mapper.Map<List<TrainingViewModel>>(trainings);

            return vm;
        }

        public async Task<List<TopicViewModel>> GetAllTopicsAsync()
        {
            var topics = await _topicRepository.GetTopicsWithDetails().ToListAsync();
            var vmList = _mapper.Map<List<TopicViewModel>>(topics);
            return vmList;
        }
        
        public async Task<List<TopicViewModel>> GetTopicsByTrainingIdAsync(int trainingId)
        {
            var topics = await _topicRepository.GetTopicsWithDetails()
                .Where(t => t.TrainingId == trainingId)
                .ToListAsync();

            if (topics == null || topics.Count == 0)
            {
                return new List<TopicViewModel>();
            }

            return _mapper.Map<List<TopicViewModel>>(topics);
        }

        public async Task<TopicViewModel> GetCreateViewModelAsync()
        {
            var trainings = await _trainingRepository.GetTrainings().ToListAsync();
            return new TopicViewModel
            {
                TrainingList = _mapper.Map<List<TrainingViewModel>>(trainings)
            };
        }

        public async Task<bool> TopicExistsAsync(string title)
        {
            return await _topicRepository.TopicExistsAsync(title);
        }
        #endregion

        #region Update
        public async Task UpdateTopicAsync(TopicViewModel model)
        {
            var topic = await _topicRepository.GetTopicByIdAsync(model.Id);

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(
                    model.ImageFile,
                    Enums.FolderName.TopicCoverImages.GetDescription());
                topic.CoverImageUrl = imageUrl;
            }

            topic.Title = model.Title;
            topic.Description = model.Description;
            topic.Order = model.Order;
            topic.DurationInMinutes = model.DurationInMinutes;
            topic.TrainingId = model.TrainingId;
            topic.UpdatedAt = DateTime.UtcNow;
            topic.UpdatedBy = _currentUserId;

            _topicRepository.UpdateTopic(topic);
            await _unitOfWork.SaveChangesAsync();
        }

         public async Task IncrementViewCountAsync(int topicId)
        {
            await _topicRepository.IncrementViewCountAsync(topicId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Delete
        public async Task DeleteTopicAsync(int id)
        {
            await _topicRepository.DeleteTopicAsync(id, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion
    }
}
