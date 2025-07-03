namespace Lurnyx.Services.ServiceModels
{
    public class TrainingRatingViewModel
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comments { get; set; }
        public int TrainingId { get; set; }
        public bool HasExistingRating { get; set; }

        // Navigation Properties
        public virtual TrainingViewModel Training { get; set; }

        public int ExistingRating { get; set; }
        public string ExistingComments { get; set; }
    }
}