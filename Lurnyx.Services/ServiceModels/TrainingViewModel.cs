using Lurnyx.Data.Models;
using Lurnyx.Data.Repositories;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        public string CoverImageUrl { get; set; } = string.Empty;

        [DataType(DataType.Upload)]
        [FileExtensions(Extensions = "png,jpg,jpeg", ErrorMessage = "Please upload a valid image file (PNG, JPG)")]
        public IFormFile? ImageFile { get; set; }

        [Display(Name = "Training Difficulty")]
        [Required(ErrorMessage = "Training Difficulty is required.")]
        public TrainingDifficulty Difficulty { get; set; }

        [Required(ErrorMessage = "Training Category is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Training Category must be avalid ID.")]

        [Display(Name = "Training Category")]
        public int TrainingCategoryId { get; set; }

        [Display(Name = "Training Category Name")]
        [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
        [Required(ErrorMessage = "Category name is required.")]
        public string? CategoryName { get; set; } = string.Empty;


        [Display(Name = "View Count")]
        [Range(0, int.MaxValue, ErrorMessage = "View count cannot be a negative number.")]
        public int ViewCount { get; set; } = 0;

        [Display(Name = "Rating Count")]
        [Range(0, int.MaxValue, ErrorMessage = "Rating count cannot be a negative number.")]
        public int RatingCount { get; set; } = 0;

        public string Author { get; set; } = string.Empty;

        [Display(Name = "Average Rating")]
        [Range(0.0, 5.0, ErrorMessage = "Average rating must be between 0.0 and 5.0.")]
        public double AverageRating { get; set; } = 0.0;

        [Display(Name = "Featured")]
        [Required(ErrorMessage = "Featured status is required.")]
        public bool IsFeatured { get; set; }

        public List<TrainingCategory> TrainingCatgories { get; set; } 

        [Display(Name = "Updated At")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Updated By")]
        [Range(1, int.MaxValue, ErrorMessage = "Updated By must be a valid user ID.")]
        public int UpdatedBy { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Created By")]
        [Range(1, int.MaxValue, ErrorMessage = "Created By must be a valid user ID.")]
        public int CreatedBy { get; set; }

        public List<TopicViewModel> Topics { get; set; } = new List<TopicViewModel>();

    }
}