using Lurnyx.Data.Models;

namespace Lurnyx.Data.Interfaces.Trainings
{
    public interface ITrainingRatingRepository
    {
        // Create
        Task AddTrainingRatingAsync(TrainingRating trainingRating);

        // Read
        IQueryable<TrainingRating> GetTrainingRatings();
        IQueryable<TrainingRating> GetTrainingRatingsWithDetails();
        Task<TrainingRating> GetTrainingRatingByIdAsync(int id);
        Task<bool> TrainingRatingExists(int id);

        // Update
        void UpdateTrainingRating(TrainingRating trainingRating);

        // Delete
        Task DeleteTrainingRatingAsync(int trainingRatingId, int currentUserId);
    }
}   