namespace Lurnyx.Data.Models
{
    public class TrainingCategory : SoftDeletableEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? CoverImageUrl { get; set; }
    }
}