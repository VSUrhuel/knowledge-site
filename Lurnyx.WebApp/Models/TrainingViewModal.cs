using Humanizer;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.WebApp.Models
{
    public class TrainingViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CoverImage { get; set; } = null;
        public IFormFile? ImageFile { get; set; }
        public TrainingDifficulty Difficulty { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public float AverageRating { get; set; } = 0.0f;
        public List<TopicViewModel> Topics { get; set; } = new List<TopicViewModel>();
        public int ReviewCount { get; set; } = 0;
        public List<string> Categories { get; set; } = new List<string>{
            "Programming",
            "Data Science",
            "Web Development",
            "Mobile Development",
            "Machine Learning"
        };
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; } = 1;
        public int UpdatedBy { get; set; } = 1;
        public int CategoryId { get; set; }
    }
}