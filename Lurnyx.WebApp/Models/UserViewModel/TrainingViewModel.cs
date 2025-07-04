using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.WebApp.Models.UserViewModel
{
    public class TrainingViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Instructor { get; set; }
        public string Category { get; set; }
        public string Status { get; set; } // "On Going", "Completed", "New"
        public string ImageUrl { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public string Description { get; set; }
        public string Duration { get; set; } 
        public TrainingDifficulty Difficulty { get; set; } // "Beginner", "Intermediate", "Advanced"
        public DateTime UpdatedAt { get; set; }
    }
}
