using System.ComponentModel.DataAnnotations;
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
        public string Name { get; set; }

        [Display(Name = "Details")]
        public string Metadata { get; set; } // e.g., "1 page", "1 diagram"

        [Display(Name = "Download URL")]
        public string FileAccessUrl { get; set; }

        [Display(Name = "File Type")]
        public string FileType { get; set; } // e.g., PDF, PNG, PPTX

        [Display(Name = "File Size (bytes)")]
        public long FileSize { get; set; }

        public int TopicId { get; set; }

        // The file validation is done in the view.
        [Display(Name = "File")]
        [DataType(DataType.Upload)]
        public IFormFile File { get; set; }

        public bool IsMarkedForDeletion { get; set; }
    }
}
