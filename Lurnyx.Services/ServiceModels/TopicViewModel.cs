using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Lurnyx.Data.Interfaces.Training;
using Lurnyx.Services.ServiceModels;

namespace Lurnyx.Services.ServiceModels
{
    public class TopicViewModel
    {
        public int Id { get; set; }
        public int Order { get; set; }

        [Display(Name = "Topic Title")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 200 characters.")]
        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Description")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 1000 characters.")]
        [Required(ErrorMessage = "Description is required.")]
        public string? Description { get; set; }

        [Display(Name = "Duration (in minutes)")]
        [Range(1, int.MaxValue, ErrorMessage = "Duration must be a positive number.")]
        [Required(ErrorMessage = "Duration is required.")]
        public int DurationInMinutes { get; set; }
        public string CoverImageUrl { get; set; } = string.Empty;

        [Display(Name = "Training Category")]
        public int TrainingId { get; set; }
        public int ViewCount { get; set; }

        [Display(Name = "Updated At ")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        // Navigation Properties
        public virtual TrainingViewModel? Training { get; set; }
        public virtual UserViewModel? UpdatedByUser { get; set; }

        // List of available trainings for dropdown
        public List<TrainingViewModel> TrainingList { get; set; } = new List<TrainingViewModel>();
    }
}