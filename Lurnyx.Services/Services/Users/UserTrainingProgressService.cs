using Lurnyx.Data.Interfaces.Users;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Services.Interfaces.Users;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using static Lurnyx.Resources.Constants.Enums;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Models;
namespace Lurnyx.Services.Services.Users
{
    /// <summary>
    /// Implements the service layer for retrieving and composing data for the user dashboard.
    /// </summary>
    public class UserTrainingProgressService : IUserTrainingProgressService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITrainingRepository _trainingRepo;
        private readonly IUserTrainingProgressRepository _userTrainingProgressRepo;
        private readonly IUserTopicProgressRepository _userTopicProgressRepository;
        private readonly int _currentUserId;

        public UserTrainingProgressService(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IUserTrainingProgressRepository userTrainingProgressRepo,
            ITrainingRepository trainingRepo,
            IUserTopicProgressRepository userTopicProgressRepository
            )
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
            _userTrainingProgressRepo = userTrainingProgressRepo;
            _trainingRepo = trainingRepo;
            _userTopicProgressRepository = userTopicProgressRepository;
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

        #endregion

        #region Create / Update
        
        public async Task IncrementTrainingViewCountAsync(int trainingId)
        {
            EnsureUserIsAuthenticated(_currentUserId);
            await _trainingRepo.IncrementViewCountAsync(trainingId, _currentUserId);

            var progress = await _userTrainingProgressRepo.GetTrainingProgressAsync(_currentUserId, trainingId);

            if (progress != null)
            {
                await _userTrainingProgressRepo.IncrementViewCountAsync(_currentUserId, trainingId);
            }
            else
            {
                var newProgress = new UserTrainingProgress
                {
                    TrainingId = trainingId,
                    Status = TrainingProgressStatusValue.VIEWED,
                    ViewCount = 1,
                    LastAccessedAt = DateTime.UtcNow
                };
                await _userTrainingProgressRepo.AddAsync(newProgress, _currentUserId);
            }

            await _unitOfWork.SaveChangesAsync();
        }


        public async Task RecordTrainingProgressAsync(int trainingId, TrainingProgressStatusValue statusValue)
        {
            EnsureUserIsAuthenticated(_currentUserId);

            var progress = await _userTrainingProgressRepo.GetTrainingProgressAsync(_currentUserId, trainingId);

            if (progress == null)
            {
                progress = new UserTrainingProgress
                {
                    TrainingId = trainingId,
                    Status = statusValue,
                    ViewCount = 0,
                    LastAccessedAt = DateTime.UtcNow,
                    StartedAt = (statusValue == TrainingProgressStatusValue.STARTED || statusValue == TrainingProgressStatusValue.ENROLLED) ? DateTime.UtcNow : null,
                    CompletedAt = (statusValue == TrainingProgressStatusValue.COMPLETED) ? DateTime.UtcNow : null
                };
                await _userTrainingProgressRepo.AddAsync(progress, _currentUserId);
            }
            else if (progress.Status != statusValue)
            {
                progress.Status = statusValue;
                progress.LastAccessedAt = DateTime.UtcNow;
                if (statusValue == TrainingProgressStatusValue.COMPLETED)
                {
                    progress.CompletedAt = DateTime.UtcNow;
                }
                else if ((statusValue == TrainingProgressStatusValue.STARTED || statusValue == TrainingProgressStatusValue.ENROLLED) && progress.StartedAt == null)
                {
                    progress.StartedAt = DateTime.UtcNow;
                }
                _userTrainingProgressRepo.Update(progress, _currentUserId);
            }

            await _unitOfWork.SaveChangesAsync();
        }


        public async Task MarkTrainingAsCompleteAsync(int trainingId)
        {
            EnsureUserIsAuthenticated(_currentUserId);

            var progress = await _userTrainingProgressRepo.GetTrainingProgressAsync(_currentUserId, trainingId);
            if (progress == null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.TrainingProgressDoesNotExist);
            }

            if (progress.Status != TrainingProgressStatusValue.COMPLETED)
            {
                progress.Status = TrainingProgressStatusValue.COMPLETED;
                progress.CompletedAt = DateTime.UtcNow;
                progress.LastAccessedAt = DateTime.UtcNow;
                _userTrainingProgressRepo.Update(progress, _currentUserId);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        #endregion

        #region Read

        public async Task<UserTrainingProgress> GetTrainingProgressAsync(int userId, int trainingId)
        {
            EnsureUserIsAuthenticated(userId);
            return await _userTrainingProgressRepo.GetTrainingProgressAsync(userId, trainingId);
        }

        public async Task<bool> CheckTrainingCompletionAsync(int trainingId)
        {
            var progress = await _userTrainingProgressRepo.GetTrainingProgressAsync(_currentUserId, trainingId);
            if (progress == null)
                return false;

            var training = await _trainingRepo.GetByIdWithDetailsAsync(trainingId);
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

        public async Task<(TrainingProgressStatusValue? Status, bool IsCompleted)> GetUserTrainingStatusInfoAsync(int trainingId)
        {
            EnsureUserIsAuthenticated(_currentUserId);

            var progress = await _userTrainingProgressRepo.GetTrainingProgressAsync(_currentUserId, trainingId);

            if (progress == null)
            {
                return (null, false);
            }

            bool isCompleted = false;

            if (progress.Status == TrainingProgressStatusValue.COMPLETED)
            {
                isCompleted = true;
            }
            else if (progress.Status == TrainingProgressStatusValue.ENROLLED)
            {
                isCompleted = await CheckTrainingCompletionAsync(trainingId);
                if (isCompleted)
                {
                    await MarkTrainingAsCompleteAsync(trainingId);
                    progress.Status = TrainingProgressStatusValue.COMPLETED;
                }
            }

            return (progress.Status, isCompleted);
        }

        #endregion
    }
}