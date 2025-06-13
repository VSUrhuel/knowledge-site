namespace Lurnyx.Data.Models
{
    public class ResourceMaterial : SoftDeletableEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Metadata { get; set; }
        public string FileAccessUrl { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public int? FileSize { get; set; }
        public int TopicId { get; set; }

        // Navigation Properties
        public virtual Topic? Topic { get; set; }
    }
}