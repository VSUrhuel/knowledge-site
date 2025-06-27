namespace Lurnyx.WebApp.Models.UserViewModel
{
    public class BrowseTrainingsViewModel
    {
        public List<TrainingCard> Trainings { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string SearchQuery { get; set; }
        public string RatingFilter { get; set; }
        public string CategoryFilter { get; set; }
    }
}
