using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Lurnyx.Data {
    /// <summary>
    /// A static class to provide initial data for the database.
    /// </summary>
    public static class DataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(UserSeeder.Seed());
            modelBuilder.Entity<TrainingCategory>().HasData(TrainingCategorySeeder.Seed());
            modelBuilder.Entity<Training>().HasData(TrainingSeeder.Seed());
            modelBuilder.Entity<Topic>().HasData(TopicSeeder.Seed());
            modelBuilder.Entity<ResourceMaterial>().HasData(ResourceMaterialSeeder.Seed());
            modelBuilder.Entity<TrainingRating>().HasData(TrainingRatingSeeder.Seed());
        }
    }
}