using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Lurnyx.Services.ServiceModels
{
    public class TopicViewModel
    {
        [AllowNull]
        public int Id { get; set; }

        [Display(Name = "Order Number")]
        [Range(1, int.MaxValue, ErrorMessage = "Order must be a positive number.")]
        [Required(ErrorMessage = "Order number is required.")]
        public int Order { get; set; }

        [Display(Name = "Topic Title")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 200 characters.")]
        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Description")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 1000 characters.")]
        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }

        [Display(Name = "Duration (in minutes)")]
        [Range(1, int.MaxValue, ErrorMessage = "Duration must be a positive number.")]
        [Required(ErrorMessage = "Duration is required.")]
        public int DurationInMinutes { get; set; }

        [AllowNull]
        public string CoverImageUrl { get; set; } = string.Empty;

        // The file validation is done in the view.
        [Display(Name = "Image File")]
        [DataType(DataType.Upload)]
        [AllowNull]
        public IFormFile ImageFile { get; set; }
        
        public int ViewCount { get; set; }

        [Display(Name = "Training")]
        [AllowNull]
        public int TrainingId { get; set; }

        // Auditable Fields
        [Display(Name = "Updated At ")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual UserViewModel UpdatedByUser { get; set; }
        
        public virtual TrainingViewModel Training { get; set; }

        public List<TrainingViewModel> TrainingList { get; set; } = new();
        
        public List<ResourceMaterialViewModel> ResourceMaterials { get; set; } = new();

        [Display(Name = "Add New Files")]
        [AllowNull]
        public List<NewResourceInputViewModel> NewResources { get; set; } = new();
    }
}