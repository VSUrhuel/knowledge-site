
namespace Lurnyx.WebApp.Models
{
    public class TopicViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
       
        public string CoverImage { get; set; } = null;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; } = 1;
        public int UpdatedBy { get; set; } = 1;
        public int TrainingId { get; set; }
    }
}