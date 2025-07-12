using AutoMapper;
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
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly int _currentUserId;
        private readonly IUserTrainingProgressRepository _userTrainingProgressRepo;
        private readonly ITrainingRepository _trainingRepo;
        private readonly IUserTopicProgressRepository _userTopicProgressRepository;

        public UserTrainingProgressService(
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IUserTrainingProgressRepository userTrainingProgressRepo,
            ITrainingRepository trainingRepo,
            IUserTopicProgressRepository userTopicProgressRepository
            )
        {
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userTrainingProgressRepo = userTrainingProgressRepo;
            _trainingRepo = trainingRepo;
            _unitOfWork = unitOfWork;
            _userTopicProgressRepository = userTopicProgressRepository;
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


        public async Task RecordTrainingProgressAsync(int trainingId, TrainingProgressStatusValue statusValue)
        {
            EnsureUserIsAuthenticated(_currentUserId);
            var training = await _trainingRepo.GetByIdAsync(trainingId);

            var trainingProgress = await GetAllTrainingProgressAsync(_currentUserId);

            if (trainingProgress.Any(p => p.TrainingId == trainingId))
            {
                var existingProgress = await _userTrainingProgressRepo.GetTrainingProgressAsync(_currentUserId, trainingId);
                existingProgress.Status = statusValue;
                existingProgress.LastAccessedAt = DateTime.UtcNow;
                existingProgress.ViewCount++;
                if (statusValue == TrainingProgressStatusValue.COMPLETED)
                {
                    existingProgress.CompletedAt = DateTime.UtcNow;
                }
                else if (statusValue == TrainingProgressStatusValue.STARTED)
                {
                    existingProgress.StartedAt = DateTime.UtcNow;
                }
                _userTrainingProgressRepo.Update(existingProgress, _currentUserId);
            }
            else
            {
                var progress = new UserTrainingProgress
                {
                    TrainingId = trainingId,
                    Status = TrainingProgressStatusValue.VIEWED,
                    ViewCount = 1,
                    LastAccessedAt = DateTime.UtcNow,
                    CreatedBy = _currentUserId,
                    UpdatedBy = _currentUserId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await _userTrainingProgressRepo.AddAsync(progress, _currentUserId);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> CheckTrainingStatusAsync(int trainingId, TrainingProgressStatusValue statusValue)
        {
            EnsureUserIsAuthenticated(_currentUserId);
            var progress = await _userTrainingProgressRepo.GetTrainingProgressAsync(_currentUserId, trainingId);
            return progress != null && progress.Status == statusValue;
        }


        public async Task<UserTrainingProgress> GetTrainingProgressAsync(int userId, int trainingId)
        {
            EnsureUserIsAuthenticated(userId);
            var progress = await _userTrainingProgressRepo.GetTrainingProgressAsync(userId, trainingId);

            return progress;
        }


        public async Task<List<UserTrainingProgress>> GetAllTrainingProgressAsync(int userId)
        {
            EnsureUserIsAuthenticated(userId);
            var progressList = await _userTrainingProgressRepo.GetAllTrainingProgressAsync(userId);
            return progressList;
        }

        public async Task MarkTrainingAsCompleteAsync(int trainingId)
        {
            EnsureUserIsAuthenticated(_currentUserId);

            var progress = await _userTrainingProgressRepo.GetTrainingProgressAsync(_currentUserId, trainingId);
            if (progress == null)
            {
                throw new KeyNotFoundException(Lurnyx.Resources.Messages.Errors.TrainingProgressDoesNotExist);
            }

            progress.Status = TrainingProgressStatusValue.COMPLETED;
            progress.CompletedAt = DateTime.UtcNow;
            progress.LastAccessedAt = DateTime.UtcNow;
            progress.ViewCount++;
            _userTrainingProgressRepo.Update(progress, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }


        public async Task<bool> CheckTrainingCompletionAsync(int trainingId)
        {
            var progress = await _userTrainingProgressRepo.GetTrainingProgressAsync(_currentUserId, trainingId);
            if (progress == null)
            {
                return false; 
            }

            var training = await _trainingRepo.GetByIdWithDetailsAsync(trainingId);
            var topics = training?.Topics;

            if (topics == null || !topics.Any())
            {
                return true;
            }

            foreach (var topic in topics)
            {
                var topicProgress = await _userTopicProgressRepository.GetTopicProgressAsync(_currentUserId, topic.Id);
                if (topicProgress == null || topicProgress.Status != TopicProgressStatusValue.COMPLETED)
                {
                    return false; 
                }
            }
            return true; 
        }
    }
}