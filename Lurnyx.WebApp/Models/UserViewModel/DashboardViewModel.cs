namespace Lurnyx.WebApp.Models.UserViewModel
{
    public class DashboardViewModel
    {
        public DashboardStats Stats { get; set; }
        public List<RecentActivity> RecentActivities { get; set; }
        public LearningProgress Progress { get; set; }
        public List<SuggestedTraining> SuggestedTrainings { get; set; }
    }
}
