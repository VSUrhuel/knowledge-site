using Lurnyx.Services.ServiceModels;

namespace Lurnyx.WebApp.Models.UserDto
{
    public class DashboardViewModel
    {
        public DashboardStatsDto Stats { get; set; }
        public List<RecentActivityDto> RecentActivities { get; set; }
        public LearningProgressDto Progress { get; set; }
        public List<SuggestedTrainingDto> SuggestedTrainings { get; set; }
    }
}
