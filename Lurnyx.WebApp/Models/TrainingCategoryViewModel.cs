namespace Lurnyx.WebApp.Models
{
    public class TrainingCategoryViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CoverImage { get; set; } = string.Empty;
        public IFormFile? ImageFile { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TrainingCount { get; set; } = 0;
        public int TopicCount { get; set; } = 0;
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; } = 1;
        public int UpdatedBy { get; set; } = 1;
    }
}