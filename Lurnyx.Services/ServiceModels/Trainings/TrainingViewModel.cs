using Lurnyx.Data.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.Services.ServiceModels
{
    public class TrainingViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 1000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Cover Image URL")]
        [Url(ErrorMessage = "Invalid URL format.")]
        public string CoverImageUrl { get; set; } = null;

        // The file validation is done in the view.
        [Display(Name = "Image File")]
        [DataType(DataType.Upload)]
        public IFormFile ImageFile { get; set; }

        [Display(Name = "Training Difficulty")]
        [Required(ErrorMessage = "Training Difficulty is required.")]
        public TrainingDifficulty Difficulty { get; set; }

        [Display(Name = "Featured")]
        public bool IsFeatured { get; set; }

        [Display(Name = "View Count")]
        [Range(0, int.MaxValue, ErrorMessage = "View count cannot be a negative number.")]
        public int ViewCount { get; set; } = 0;

        [Display(Name = "Rating Count")]
        [Range(0, int.MaxValue, ErrorMessage = "Rating count cannot be a negative number.")]

        public string Author { get; set; } = string.Empty;

        // Auditing Properties
        [Display(Name = "Created By")]
        [Range(1, int.MaxValue, ErrorMessage = "Created By must be a valid user ID.")]
        public int? CreatedBy { get; set; }
        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        [Display(Name = "Updated By")]
        [Range(1, int.MaxValue, ErrorMessage = "Updated By must be a valid user ID.")]
        public int? UpdatedBy { get; set; }
        [Display(Name = "Updated At")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public int RatingCount { get; set; } = 0;

        [Display(Name = "Average Rating")]
        [Range(0.0, 5.0, ErrorMessage = "Average rating must be between 0.0 and 5.0.")]
        public double AverageRating { get; set; } = 0.0;

        // Foreign Key & Navigation Properties
        [Display(Name = "Training Category")]
        public int? TrainingCategoryId { get; set; }

        public virtual TrainingCategoryViewModel TrainingCategory { get; set; }

        public List<TrainingCategoryViewModel> CategoryList { get; set; } = new List<TrainingCategoryViewModel>();

        public List<TopicViewModel> Topics { get; set; } = new List<TopicViewModel>();
        public TrainingRatingViewModel UserRating { get; set; }
    }
}
