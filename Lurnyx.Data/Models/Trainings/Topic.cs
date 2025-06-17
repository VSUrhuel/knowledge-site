namespace Lurnyx.Data.Models
{
    public class Topic : SoftDeletableEntity
    {
        public int Id { get; set; }
        public int Order { get; set; }
        public string? CoverImageUrl { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DurationInMinutes { get; set; }
        public int TrainingId { get; set; }
        public int ViewCount { get; set; }

        // Navigation Properties
        public virtual Training? Training { get; set; }
        public virtual ICollection<ResourceMaterial>? ResourceMaterials { get; set; }
        public virtual ICollection<UserTopicProgress>? UserProgresses { get; set; }
    }
}