namespace Lurnyx.Services.ServiceModels
{
    public class TrainingRatingViewModel
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comments { get; set; }
        public int TrainingId { get; set; }

        // Navigation Properties
        public virtual TrainingViewModel Training { get; set; }

        // Metadata
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public UserViewModel CreatedByUser { get; set; }
        public UserViewModel UpdatedByUser { get; set; }
    }
}