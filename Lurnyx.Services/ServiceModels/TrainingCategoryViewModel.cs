using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lurnyx.Services.ServiceModels
{
    public class TrainingCategoryViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string Name { get; set; } = string.Empty;

         [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Cover Image URL")]
        [Url(ErrorMessage = "Invalid URL format.")]
        public string CoverImageUrl { get; set; } = string.Empty;

        [Display(Name = "Image File")]
        [DataType(DataType.Upload)]
        [FileExtensions(Extensions = "jpg,jpeg,png,gif", ErrorMessage = "Please upload a valid image file (jpg, jpeg, png, gif).")]
        [MaxLength(2 * 1024 * 1024, ErrorMessage = "Image file size cannot exceed 2 MB.")]
        public IFormFile? ImageFile { get; set; }


        [Display(Name = "Training Count")]
        [Range(0, int.MaxValue, ErrorMessage = "Training count cannot be a negative number.")]
        public int TrainingCount { get; set; } = 0;

        public List<TrainingViewModel> Trainings { get; set; } = new List<TrainingViewModel>();

        [Display(Name = "Topic Count")]
        [Range(0, int.MaxValue, ErrorMessage = "Topic count cannot be a negative number.")]
        public int TopicCount { get; set; }

        [Display(Name = "Updated At")]
        public DateTime UpdatedAt { get; set; }

        [Display(Name = "Updated By")]
        [Range(1, int.MaxValue, ErrorMessage = "Updated By must be a valid user ID.")]
        public int UpdatedBy { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Created By")]
        [Range(1, int.MaxValue, ErrorMessage = "Created By must be a valid user ID.")]
        public int CreatedBy { get; set; }

    }
}
