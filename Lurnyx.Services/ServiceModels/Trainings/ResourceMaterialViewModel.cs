using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Http;

namespace Lurnyx.Services.ServiceModels
{
    /// <summary>
    /// Represents a downloadable resource material associated with a topic.
    /// </summary>
    public class ResourceMaterialViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Resource Name")]
        [AllowNull]
        public string Name { get; set; }

        [StringLength(15)]
        [Display(Name = "Details")]
        [AllowNull]
        // e.g., "1 page", "2 slides", "01:10:32"
        public string Metadata { get; set; } 

        [Display(Name = "Download URL")]
        [AllowNull]
        public string FileAccessUrl { get; set; }

        [Display(Name = "File Type")]
        [AllowNull]
        // e.g., PDF, PNG, PPTX
        public string FileType { get; set; }

        [Display(Name = "File Size (bytes)")]
        [AllowNull]
        public long FileSize { get; set; }


        // The file validation is done in the view.
        [Display(Name = "File")]
        [DataType(DataType.Upload)]
        [AllowNull]
        public IFormFile File { get; set; }

        public bool IsMarkedForDeletion { get; set; }

        // Navigation properties
        public int TopicId { get; set; }
    }
}
