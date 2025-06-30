using Lurnyx.Services.ServiceModels;

namespace Lurnyx.WebApp.Models
{
    public class PaginationTrainingsViewModel
    {
        public List<TrainingViewModel> Trainings { get; set; }
        public List<string> TrainingCategories { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string SearchQuery { get; set; }
        public string RatingFilter { get; set; }
        public string CategoryFilter { get; set; }
    }
}
