using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Lurnyx.WebApp.Models.UserViewModel
{
    public class UserProfileViewModel
    {
        // Profile Info
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? ContactNumber { get; set; } // Optional
        public string? OrganizationName { get; set; } // Optional

        public string? ProfileImageUrl { get; set; }

        // Change profile photo
        public IFormFile? NewProfileImage { get; set; }

        // Activity Summary
        public int TrainingsRated { get; set; }
        public int TrainingsViewed { get; set; }
        public double AverageRatingGiven { get; set; }
        public int YearsAsMember { get; set; }
    }
}