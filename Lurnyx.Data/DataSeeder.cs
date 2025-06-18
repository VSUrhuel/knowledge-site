using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.Data {
  /// <summary>
  /// A static class to provide initial data for the database.
  /// </summary>
  public static class DataSeeder {
    public static void Seed(ModelBuilder modelBuilder) {
      var now = DateTime.UtcNow;
      int workFactor = 15;

      // 1. Seed Users
      var users = new List < User > {
        new User {
          Id = 1,
            FirstName = "Super",
            LastName = "Admin",
            Email = "superadmin@lurnyx.com",
            Password = BCrypt.Net.BCrypt.HashPassword("superadmin", workFactor),
            ProfileImageUrl = "https://placehold.co/400x400/png",
            Role = UserRole.SUPER_ADMIN,
            CreatedAt = now,
            UpdatedAt = now,
            CreatedBy = 1,
            UpdatedBy = 1
        },
        new User {
          Id = 2,
            FirstName = "Admin",
            LastName = "User",
            Email = "admin@lurnyx.com",
            Password = BCrypt.Net.BCrypt.HashPassword("admin", workFactor),
            ProfileImageUrl = "https://placehold.co/400x400/png",
            Role = UserRole.ADMIN,
            CreatedAt = now,
            UpdatedAt = now,
            CreatedBy = 2,
            UpdatedBy = 2
        },
        new User {
          Id = 3,
            FirstName = "Generic",
            LastName = "User",
            Email = "user@lurnyx.com",
            Password = BCrypt.Net.BCrypt.HashPassword("user", workFactor),
            ProfileImageUrl = "https://placehold.co/400x400/png",
            Role = UserRole.USER,
            CreatedAt = now,
            UpdatedAt = now,
            CreatedBy = 3,
            UpdatedBy = 3
        },
        new User {
          Id = 4,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@lurnyx.com",
            Password = BCrypt.Net.BCrypt.HashPassword("johndoe", workFactor),
            ProfileImageUrl = "https://placehold.co/400x400/png",
            Role = UserRole.USER,
            CreatedAt = now, UpdatedAt = now,
            CreatedBy = 1,
            UpdatedBy = 1
        },
        new User {
          Id = 5,
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane.smith@lurnyx.com",
            Password = BCrypt.Net.BCrypt.HashPassword("janesmith", workFactor),
            ProfileImageUrl = "https://placehold.co/400x400/png",
            Role = UserRole.USER,
            CreatedAt = now,
            UpdatedAt = now,
            CreatedBy = 1,
            UpdatedBy = 1
        }
      };
      modelBuilder.Entity < User > ().HasData(users);

      // 2. Seed Training Categories 
      var categories = new List < TrainingCategory > {
        new TrainingCategory {
          Id = 1, Name = "Programming", Description = "Learn programming languages", CoverImageUrl = "https://placehold.co/600x400/png", CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new TrainingCategory {
          Id = 2, Name = "Data Science", Description = "Explore data science concepts", CoverImageUrl = "https://placehold.co/600x400/png", CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new TrainingCategory {
          Id = 3, Name = "Web Development", Description = "Build modern web applications", CoverImageUrl = "https://placehold.co/600x400/png", CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new TrainingCategory {
          Id = 4, Name = "Mobile Development", Description = "Create mobile applications", CoverImageUrl = "https://placehold.co/600x400/png", CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new TrainingCategory {
          Id = 5, Name = "Machine Learning", Description = "Learn machine learning techniques", CoverImageUrl = "https://placehold.co/600x400/png", CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        }
      };
      modelBuilder.Entity < TrainingCategory > ().HasData(categories);

      // 3. Seed Trainings
      var trainings = new List < Training > {
        new Training {
          Id = 1, TrainingCategoryId = 1, Title = "Introduction to Programming", Description = "Learn the basics of programming.", Difficulty = TrainingDifficulty.BEGINNER, IsFeatured = true, CoverImageUrl = "https://placehold.co/600x300/png", CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new Training {
          Id = 2, TrainingCategoryId = 2, Title = "Advanced Data Science", Description = "Deep dive into data science techniques.", Difficulty = TrainingDifficulty.ADVANCED, IsFeatured = true, CoverImageUrl = "https://placehold.co/600x300/png", CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new Training {
          Id = 3, TrainingCategoryId = 3, Title = "Web Development Essentials", Description = "Build modern web applications.", Difficulty = TrainingDifficulty.INTERMEDIATE, IsFeatured = false, CoverImageUrl = "https://placehold.co/600x300/png", CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new Training {
          Id = 4, TrainingCategoryId = 4, Title = "Mobile App Development", Description = "Create mobile applications for Android and iOS.", Difficulty = TrainingDifficulty.INTERMEDIATE, IsFeatured = true, CoverImageUrl = "https://placehold.co/600x300/png", CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new Training {
          Id = 5, TrainingCategoryId = 5, Title = "Machine Learning Basics", Description = "Learn the fundamentals of machine learning.", Difficulty = TrainingDifficulty.BEGINNER, IsFeatured = false, CoverImageUrl = "https://placehold.co/600x300/png", CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new Training {
          Id = 6, TrainingCategoryId = 3, Title = "Introduction to ASP.NET Core", Description = "Build modern web apps with .NET.", Difficulty = TrainingDifficulty.BEGINNER, IsFeatured = true, CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        }
      };
      modelBuilder.Entity < Training > ().HasData(trainings);

      // 4. Seed Topics
      var topics = new List < Topic > {
        // Topics for Training 1: Intro to Programming
        new Topic {
          Id = 1, TrainingId = 1, Order = 1, Title = "What is Programming?", Description = "An overview of programming concepts.", DurationInMinutes = 25, CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new Topic {
          Id = 2, TrainingId = 1, Order = 2, Title = "Variables and Data Types", Description = "Understanding how to store information.", DurationInMinutes = 45, CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },

        // Topics for Training 6: Intro to ASP.NET Core
        new Topic {
          Id = 3, TrainingId = 6, Order = 1, Title = "Getting Started", Description = "Setting up your development environment.", DurationInMinutes = 30, CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new Topic {
          Id = 4, TrainingId = 6, Order = 2, Title = "Understanding MVC", Description = "The Model-View-Controller pattern.", DurationInMinutes = 60, CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new Topic {
          Id = 5, TrainingId = 6, Order = 3, Title = "Working with Data", Description = "Using Entity Framework Core.", DurationInMinutes = 90, CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        }
      };
      modelBuilder.Entity < Topic > ().HasData(topics);

      // 5. Seed Resource Materials
      var resources = new List < ResourceMaterial > {
        new ResourceMaterial {
          Id = 1, TopicId = 3, Name = "Setup Guide", FileAccessUrl = "/downloads/setup-guide.pdf", FileType = "PDF", FileSize = 1024, CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new ResourceMaterial {
          Id = 2, TopicId = 4, Name = "MVC Diagram", FileAccessUrl = "https://placehold.co/600x400/png", FileType = "PNG", FileSize = 256, CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        },
        new ResourceMaterial {
          Id = 3, TopicId = 5, Name = "Sample Project", FileAccessUrl = "/downloads/sample-project.zip", FileType = "ZIP", FileSize = 5120, CreatedAt = now, UpdatedAt = now, CreatedBy = 2, UpdatedBy = 2
        }
      };
      modelBuilder.Entity < ResourceMaterial > ().HasData(resources);

      // 6. Seed Training Ratings
      var ratings = new List < TrainingRating > {
        new TrainingRating {
          Id = 1, TrainingId = 1, Rating = 5, Comments = "Excellent course for beginners!", CreatedAt = now, UpdatedAt = now, CreatedBy = 4, UpdatedBy = 4
        },
        new TrainingRating {
          Id = 2, TrainingId = 1, Rating = 4, Comments = "Good content, but could use more examples.", CreatedAt = now, UpdatedAt = now, CreatedBy = 5, UpdatedBy = 5
        },
        new TrainingRating {
          Id = 3, TrainingId = 2, Rating = 5, Comments = "Very detailed and informative.", CreatedAt = now, UpdatedAt = now, CreatedBy = 4, UpdatedBy = 4
        },
        new TrainingRating {
          Id = 4, TrainingId = 6, Rating = 5, Comments = "Great introduction to .NET!", CreatedAt = now, UpdatedAt = now, CreatedBy = 5, UpdatedBy = 5
        }
      };
      modelBuilder.Entity < TrainingRating > ().HasData(ratings);
    }
  }
}