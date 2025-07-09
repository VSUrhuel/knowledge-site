using AutoMapper;
using Lurnyx.Data.Interfaces.Users;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Services.Interfaces.Users;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.Services.Services
{
    /// <summary>
    /// Implements the service layer for retrieving and composing data for the user dashboard.
    /// </summary>
    public class UserDashboardService : IUserDashboardService
    {
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly int _currentUserId;

        // Repositories
        private readonly IUserTrainingProgressRepository _userTrainingProgressRepo;
        private readonly IUserTopicProgressRepository _userTopicProgressRepo;
        private readonly IUserResourceDownloadRepository _userResourceDownloadRepo;
        private readonly ITrainingRepository _trainingRepo;
        private readonly ITrainingRatingRepository _ratingRepo;

        public UserDashboardService(
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IUserTrainingProgressRepository userTrainingProgressRepo,
            IUserTopicProgressRepository userTopicProgressRepo,
            IUserResourceDownloadRepository userResourceDownloadRepo,
            ITrainingRepository trainingRepo,
            ITrainingRatingRepository ratingRepo)
        {
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userTrainingProgressRepo = userTrainingProgressRepo;
            _userTopicProgressRepo = userTopicProgressRepo;
            _userResourceDownloadRepo = userResourceDownloadRepo;
            _trainingRepo = trainingRepo;
            _ratingRepo = ratingRepo;

            _currentUserId = GetCurrentUserId();
        }

        public async Task<DashboardDto> GetDashboardDataAsync()
        {
            EnsureUserIsAuthenticated(_currentUserId);

            var statsTask = GetStatsAsync(_currentUserId);
            var progressTask = GetLearningProgressAsync(_currentUserId);
            var recentActivitiesTask = GetRecentActivitiesAsync(_currentUserId);
            var suggestedTrainingsTask = GetSuggestedTrainingsAsync(_currentUserId);

            await Task.WhenAll(statsTask, progressTask, recentActivitiesTask, suggestedTrainingsTask);

            return new DashboardDto
            {
                Stats = await statsTask,
                Progress = await progressTask,
                RecentActivities = await recentActivitiesTask,
                SuggestedTrainings = await suggestedTrainingsTask
            };
        }

        #region Private Helpers

        private async Task<DashboardStatsDto> GetStatsAsync(int userId)
        {
            var mostViewedTask = _userTrainingProgressRepo.GetMostViewedTrainingProgressAsync(userId);
            var downloadsTask = _userResourceDownloadRepo.GetAllResourceDownloadsAsync(userId);
            var ratingsTask = _ratingRepo.GetRatingsByUserIdAsync(userId);

            await Task.WhenAll(mostViewedTask, downloadsTask, ratingsTask);

            var mostViewed = await mostViewedTask;
            var downloads = await downloadsTask;
            var ratings = await ratingsTask;

            return new DashboardStatsDto
            {
                TotalTrainingsDownloaded = downloads.Sum(d => d.DownloadCount),
                TrainingsRated = ratings.Count,
                MostViewedTraining = mostViewed?.Training?.Title ?? "N/A",
                MostViewedTrainingViews = $"{mostViewed?.ViewCount ?? 0} views",
                TotalTrainingsDownloadedChange = "+5%", // Placeholder for change logic
                TrainingsRatedChange = "+2%" // Placeholder for change logic
            };
        }

        private async Task<LearningProgressDto> GetLearningProgressAsync(int userId)
        {
            var allProgressTask = _userTrainingProgressRepo.GetAllTrainingProgressAsync(userId);
            var streakTask = CalculateStudyStreakAsync(userId);
            var avgRatingTask = _ratingRepo.GetAverageRatingByUserIdAsync(userId);

            await Task.WhenAll(allProgressTask, streakTask, avgRatingTask);

            var allProgress = await allProgressTask;
            int completionRate = 0;
            if (allProgress.Any())
            {
                var completedCount = allProgress.Count(p => p.Status == TrainingProgressStatusValue.COMPLETED);
                completionRate = (int)Math.Round((double)completedCount / allProgress.Count * 100);
            }

            return new LearningProgressDto
            {
                CompletionRate = completionRate,
                StudyStreak = await streakTask,
                AverageRating = await avgRatingTask
            };
        }

        private async Task<List<RecentActivityDto>> GetRecentActivitiesAsync(int userId)
        {
            var trainingTask = _userTrainingProgressRepo.GetRecentTrainingProgressAsync(userId, 5);
            var topicTask = _userTopicProgressRepo.GetRecentTopicProgressAsync(userId, 5);
            var downloadTask = _userResourceDownloadRepo.GetRecentResourceDownloadsAsync(userId, 5);

            await Task.WhenAll(trainingTask, topicTask, downloadTask);

            var activities = new List<RecentActivityDto>();
            activities.AddRange((await trainingTask).Select(p => new RecentActivityDto { Action = $"{p.Status}", Training = p.Training?.Title ?? "a training", TimeAgo = GetTimeAgo(p.LastAccessedAt), Icon = "play.svg", Timestamp = p.LastAccessedAt }));
            activities.AddRange((await topicTask).Select(p => new RecentActivityDto { Action = "Viewed", Training = p.Topic?.Title ?? "a topic", TimeAgo = GetTimeAgo(p.LastAccessedAt), Icon = "completecookie.svg", Timestamp = p.LastAccessedAt }));
            activities.AddRange((await downloadTask).Select(d => new RecentActivityDto { Action = "Downloaded", Training = d.ResourceMaterial?.Name ?? "a resource", TimeAgo = GetTimeAgo(d.LastDownloadedAt), Icon = "downloadwhite.svg", Timestamp = d.LastDownloadedAt }));

            return activities.OrderByDescending(a => a.Timestamp).Take(5).ToList();
        }

        private async Task<List<SuggestedTrainingDto>> GetSuggestedTrainingsAsync(int userId)
        {
            var trainings = await _trainingRepo.GetSuggestedTrainingsForUserAsync(userId, 4);
            return _mapper.Map<List<SuggestedTrainingDto>>(trainings);
        }

        private async Task<int> CalculateStudyStreakAsync(int userId)
        {
            var trainingDatesTask = _userTrainingProgressRepo.GetTrainingActivityDatesAsync(userId);
            var topicDatesTask = _userTopicProgressRepo.GetTopicActivityDatesAsync(userId);
            var downloadDatesTask = _userResourceDownloadRepo.GetDownloadActivityDatesAsync(userId);

            await Task.WhenAll(trainingDatesTask, topicDatesTask, downloadDatesTask);

            var activityDates = (await trainingDatesTask)
                .Concat(await topicDatesTask)
                .Concat(await downloadDatesTask)
                .Select(d => d.Date)
                .Distinct()
                .OrderByDescending(d => d)
                .ToList();

            if (!activityDates.Any()) return 0;

            var today = DateTime.UtcNow.Date;
            var streak = 0;

            if (activityDates.FirstOrDefault() == today || activityDates.FirstOrDefault() == today.AddDays(-1))
            {
                streak = 1;
                for (int i = 0; i < activityDates.Count - 1; i++)
                {
                    if ((activityDates[i] - activityDates[i + 1]).TotalDays == 1)
                    {
                        streak++;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            return streak;
        }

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
                throw new UnauthorizedAccessException("User is not authenticated.");
            }
        }

        private string GetTimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.UtcNow - dateTime;
            if (timeSpan.TotalMinutes < 1) return "Just now";
            if (timeSpan.TotalMinutes < 60) return $"{Math.Floor(timeSpan.TotalMinutes)}m ago";
            if (timeSpan.TotalHours < 24) return $"{Math.Floor(timeSpan.TotalHours)}h ago";
            return $"{Math.Floor(timeSpan.TotalDays)}d ago";
        }

        #endregion
    }
}
