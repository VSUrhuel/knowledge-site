using AutoMapper;
using Lurnyx.Data;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Training;
using Lurnyx.Data.Models;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;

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
        private readonly int _currentUserId;
        private readonly User _currentUser;
        private readonly List<TrainingViewModel> _trainings;

        public TopicService(
            ITopicRepository topicRepository,
            ITrainingRepository trainingRepository,
            IUserRepository userRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor)
        {
            _topicRepository = topicRepository ?? throw new ArgumentNullException(nameof(topicRepository));
            _trainingRepository = trainingRepository ?? throw new ArgumentNullException(nameof(trainingRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));

            _currentUserId = GetCurrentUserId();
            _currentUser = GetCurrentUser();
            _trainings = _mapper.Map<List<TrainingViewModel>>(_trainingRepository.GetTrainings());
        }
        #endregion

        #region Create
        public void AddTopic(TopicViewModel model)
        {
            if (TopicExists(model.Title))
            {
                throw new InvalidOperationException("A topic with this title already exists.");
            }

            var topic = _mapper.Map<Topic>(model);
            topic.CreatedAt = DateTime.UtcNow;
            topic.UpdatedAt = DateTime.UtcNow;
            topic.CreatedBy = _currentUserId;
            topic.UpdatedBy = _currentUserId;
            topic.UpdatedByUser = _currentUser;
            topic.CreatedByUser = _currentUser;

            _topicRepository.AddTopic(topic);
            _unitOfWork.SaveChanges();
        }

        #endregion

        #region Read
        public TopicViewModel GetTopicById(int id)
        {
            var topic = _topicRepository.GetTopicById(id, true);
            if (topic == null) return null;

            var vm = _mapper.Map<TopicViewModel>(topic);
            vm.Training = _mapper.Map<TrainingViewModel>(topic.Training);
            vm.TrainingList = _trainings;
            vm.UpdatedByUser = _mapper.Map<UserViewModel>(_userRepository.GetUserById((int)topic.UpdatedBy));

            return vm;
        }

        public List<TopicViewModel> GetAllTopics()
        {
            var topics = _topicRepository.GetTopics(true).ToList();
            var vmList = new List<TopicViewModel>();

            foreach (var topic in topics)
            {
                var topicVm = _mapper.Map<TopicViewModel>(topic);
                topicVm.Training = _mapper.Map<TrainingViewModel>(topic.Training);
                topicVm.TrainingList = _trainings;
                topicVm.UpdatedByUser = _mapper.Map<UserViewModel>(_userRepository.GetUserById((int)topic.UpdatedBy));
                vmList.Add(topicVm);
            }

            return vmList;
        }

        public TopicViewModel GetCreateViewModel()
        {
            return new TopicViewModel
            {
                TrainingList = _trainings
            };
        }
        public bool TopicExists(string title)
        {
            return _topicRepository.TopicExists(title);
        }
        #endregion

        #region Update
        public void UpdateTopic(TopicViewModel model)
        {
            var topic = _mapper.Map<Topic>(model);
            topic.UpdatedAt = DateTime.UtcNow;
            topic.UpdatedBy = _currentUserId;
            topic.UpdatedByUser = _currentUser;

            _topicRepository.UpdateTopic(topic);
            _unitOfWork.SaveChanges();
        }

        public void DeleteTopic(int id)
        {
            _topicRepository.DeleteTopic(id, _currentUserId);
            _unitOfWork.SaveChanges();
        }
        #endregion

        #region Private Methods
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

        private User GetCurrentUser()
        {
            return _userRepository.GetUserById(_currentUserId)
                ?? throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
        }
        #endregion
    }
}