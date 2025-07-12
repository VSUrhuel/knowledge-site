using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Interfaces.Users;
using Lurnyx.Data.Models;
using Lurnyx.Services.Interfaces.Users;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.Services.Services.Users
{
    public class UserTopicProgressService : IUserTopicProgressService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITrainingRepository _trainingRepository;
        private readonly ITopicRepository _topicRepository;
        private readonly IUserTrainingProgressRepository _userTrainingProgressRepository;
        private readonly IUserTopicProgressRepository _userTopicProgressRepository;
        private readonly IUserResourceDownloadRepository _userResourceDownloadRepository;
        private readonly int _currentUserId;

        public UserTopicProgressService(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            ITrainingRepository trainingRepository,
            ITopicRepository topicRepository,
            IUserTrainingProgressRepository userTrainingProgressRepository,
            IUserTopicProgressRepository userTopicProgressRepository,
            IUserResourceDownloadRepository userResourceDownloadRepository
            )
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
            _topicRepository = topicRepository;
            _trainingRepository = trainingRepository;
            _userTrainingProgressRepository = userTrainingProgressRepository;
            _userTopicProgressRepository = userTopicProgressRepository;
            _userResourceDownloadRepository = userResourceDownloadRepository;
            _currentUserId = GetCurrentUserId();
        }

        #region Helpers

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
        
        private async Task MarkTrainingAsCompleteAsync(int trainingId)
        {
            var progress = await _userTrainingProgressRepository.GetTrainingProgressAsync(_currentUserId, trainingId);
            if (progress != null && progress.Status != TrainingProgressStatusValue.COMPLETED)
            {
                progress.Status = TrainingProgressStatusValue.COMPLETED;
                progress.CompletedAt = DateTime.UtcNow;
                _userTrainingProgressRepository.Update(progress, _currentUserId);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        private async Task<bool> CheckTrainingCompletionAsync(int trainingId)
        {
            var training = await _trainingRepository.GetByIdWithDetailsAsync(trainingId);
            var topics = training?.Topics;

            if (topics == null || !topics.Any())
                return true; 
            foreach (var topic in topics)
            {
                var topicProgress = await _userTopicProgressRepository.GetTopicProgressAsync(_currentUserId, topic.Id);
                if (topicProgress == null || topicProgress.Status != TopicProgressStatusValue.COMPLETED)
                    return false; 
            }

            return true; 
        }

        private async Task RecordTrainingProgressAsync(int trainingId, TrainingProgressStatusValue statusValue)
        {
            var progress = await _userTrainingProgressRepository.GetTrainingProgressAsync(_currentUserId, trainingId);
            if (progress == null)
            {
                progress = new UserTrainingProgress
                {
                    TrainingId = trainingId,
                    Status = statusValue,
                    StartedAt = DateTime.UtcNow
                };
                await _userTrainingProgressRepository.AddAsync(progress, _currentUserId);
            }
            else if (progress.Status != statusValue)
            {
                progress.Status = statusValue;
                if (statusValue == TrainingProgressStatusValue.STARTED && progress.StartedAt == null)
                {
                    progress.StartedAt = DateTime.UtcNow;
                }
                _userTrainingProgressRepository.Update(progress, _currentUserId);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        #endregion

        #region Create / Update

        public async Task IncrementTopicViewCountAsync(int topicId)
        {
            EnsureUserIsAuthenticated(_currentUserId);

            await _topicRepository.IncrementViewCountAsync(topicId, _currentUserId);

            var topicProgress = await _userTopicProgressRepository.GetTopicProgressAsync(_currentUserId, topicId);

            if (topicProgress != null)
            {
                await _userTopicProgressRepository.IncrementViewCountAsync(_currentUserId, topicId);
            }
            else
            {
                var newProgress = new UserTopicProgress
                {
                    TopicId = topicId,
                    Status = TopicProgressStatusValue.VIEWED,
                    ViewCount = 1,
                    LastAccessedAt = DateTime.UtcNow
                };
                await _userTopicProgressRepository.AddAsync(newProgress, _currentUserId);
            }

            await _unitOfWork.SaveChangesAsync();
        }
        
        public async Task RecordTopicProgressAsync(int topicId, TopicProgressStatusValue statusValue)
        {
            EnsureUserIsAuthenticated(_currentUserId);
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
        
        public async Task UpdateProgressAfterInteractionAsync(int topicId, int trainingId, bool isTopicExplicitlyCompleted = false)
        {
            EnsureUserIsAuthenticated(_currentUserId);

            var trainingProgress = await _userTrainingProgressRepository.GetTrainingProgressAsync(_currentUserId, trainingId);
            if (trainingProgress?.Status == TrainingProgressStatusValue.ENROLLED)
            {
                await RecordTrainingProgressAsync(trainingId, TrainingProgressStatusValue.STARTED);
            }   

            bool isTopicNowCompleted = isTopicExplicitlyCompleted;

            // Rule: If not explicitly completed, check if downloading this material completes the topic.
            if (!isTopicNowCompleted)
            {
                var topic = await _topicRepository.GetByIdWithDetailsAsync(topicId);
                var allMaterials = topic.ResourceMaterials;
                var downloadableCount = allMaterials.Count(r => r.FileType != "URL");

                if (downloadableCount > 0)
                {
                    var downloadedResources = await _userResourceDownloadRepository.GetDownloadsForTopicAsync(_currentUserId, topicId);
                    if (downloadedResources.Count() >= downloadableCount)
                    {
                        isTopicNowCompleted = true;
                    }
                }
                else if (allMaterials.Any())
                {
                    isTopicNowCompleted = true;
                }
            }

            // Rule: If the topic is now complete, update its status.
            if (isTopicNowCompleted)
            {
                var topicProgress = await _userTopicProgressRepository.GetTopicProgressAsync(_currentUserId, topicId);
                if (topicProgress == null)
                {
                    await _userTopicProgressRepository.AddAsync(new UserTopicProgress
                    {
                        TopicId = topicId,
                        Status = TopicProgressStatusValue.COMPLETED,
                        CompletedAt = DateTime.UtcNow
                    }, _currentUserId);
                }
                else if (topicProgress.Status != TopicProgressStatusValue.COMPLETED)
                {
                    topicProgress.Status = TopicProgressStatusValue.COMPLETED;
                    topicProgress.CompletedAt = DateTime.UtcNow;
                    _userTopicProgressRepository.Update(topicProgress, _currentUserId);
                }

                await _unitOfWork.SaveChangesAsync();

                // Rule: After completing a topic, check if the entire training is now complete.
                bool isTrainingNowCompleted = await CheckTrainingCompletionAsync(trainingId);
                if (isTrainingNowCompleted)
                {
                    await MarkTrainingAsCompleteAsync(trainingId);
                }
            }
        }

        #endregion

        #region Read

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
                if(await _userTopicProgressRepository.GetTopicProgressAsync(_currentUserId, topic.Id) != null)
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

        public async Task<UserTopicProgress> GetTopicProgressAsync(int topicId)
        {
            EnsureUserIsAuthenticated(_currentUserId);
            var progress = await _userTopicProgressRepository.GetTopicProgressAsync(_currentUserId, topicId);

            return progress;
        }

        #endregion
    }
}
