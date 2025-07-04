using Lurnyx.Resources.Constants;
using Lurnyx.Services.ServiceModels;

namespace Lurnyx.WebApp.Models
{
    public class PaginationTrainingRatingViewModel
    {
        public List<TrainingRatingViewModel> TrainingRatings { get; set; }
        public List<string> TrainingCategories { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = Const.CardsPageSize;
        public string SearchQuery { get; set; }
        public string RatingFilter { get; set; }
        public string CategoryFilter { get; set; }

    }
}
