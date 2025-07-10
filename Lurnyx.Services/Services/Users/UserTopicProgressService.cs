using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Interfaces.Users;
using Lurnyx.Data.Models;
using Lurnyx.Services.Interfaces.Users;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.Services.Services.Users
{
    public  class UserTopicProgressService : IUserTopicProgressService
    {
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly int _currentUserId;

        // Repositories
        private readonly IUserTopicProgressRepository _userTopicProgressRepository;
        private readonly ITopicRepository _topicRepository;
        private readonly ITrainingRepository _trainingRepository;

        public UserTopicProgressService(
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IUserTopicProgressRepository userTopicProgressRepository,
            ITrainingRepository trainingRepository,
            ITopicRepository topicRepository)
        {
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userTopicProgressRepository = userTopicProgressRepository;
            _topicRepository = topicRepository;
            _trainingRepository = trainingRepository;
            _unitOfWork = unitOfWork;
            _currentUserId = GetCurrentUserId();
        }

        #region Generic Helpers
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                return 0;
            }
            return currentUserId;
        }

        private void EnsureUserIsAuthenticated(int userId)
        {
            if (userId == 0)
            {
                throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            }
        }
        #endregion

        public async Task RecordTopicProgressAsync(int topicId, TopicProgressStatusValue statusValue)
        {
            EnsureUserIsAuthenticated(_currentUserId);
            var topic = await _topicRepository.GetByIdAsync(topicId);
            var topicProgress = await _userTopicProgressRepository.GetTopicProgressAsync(_currentUserId, topicId);
            if (topicProgress != null)
            {
                topicProgress.Status = statusValue;
                topicProgress.LastAccessedAt = DateTime.UtcNow;
                topicProgress.ViewCount++;
                if (statusValue == TopicProgressStatusValue.STARTED)
                {
                    topicProgress.StartedAt = DateTime.UtcNow;
                }
                else if (statusValue == TopicProgressStatusValue.COMPLETED)
                {
                    topicProgress.CompletedAt = DateTime.UtcNow;
                }
                _userTopicProgressRepository.Update(topicProgress, _currentUserId);
            }
            else
            {
                var progress = new UserTopicProgress
                {
                    TopicId = topicId,
                    Status = TopicProgressStatusValue.VIEWED,
                    LastAccessedAt = DateTime.UtcNow,
                    ViewCount = 1
                };
                await _userTopicProgressRepository.AddAsync(progress, _currentUserId);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> HasUserStartedTopicAsync(int topicId)
        {
            EnsureUserIsAuthenticated(_currentUserId);
            var progress = await _userTopicProgressRepository.GetTopicProgressAsync(_currentUserId, topicId);
            return progress != null && progress.Status != TopicProgressStatusValue.VIEWED;
        }

        public async Task ViewTopicsAsync(int trainingId)
        {
            EnsureUserIsAuthenticated(_currentUserId);
            var training = await _trainingRepository.GetByIdWithDetailsAsync(trainingId);
            foreach(var topic in training.Topics)
            {
                if(await GetTopicProgressAsync(_currentUserId, topic.Id) != null)
                {
                    continue;
                }
                var progress = new UserTopicProgress
                {
                    TopicId = topic.Id,
                    Status = TopicProgressStatusValue.VIEWED,
                    LastAccessedAt = DateTime.UtcNow,
                    ViewCount = 1,
                };
                await _userTopicProgressRepository.AddAsync(progress, _currentUserId);
            }
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<UserTopicProgress> GetTopicProgressAsync(int userId, int topicId)
        {
            EnsureUserIsAuthenticated(userId);
            var progress = await _userTopicProgressRepository.GetTopicProgressAsync(userId, topicId);

            return progress;
        }
    }
}
