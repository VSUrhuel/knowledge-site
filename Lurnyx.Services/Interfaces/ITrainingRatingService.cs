using Lurnyx.Services.ServiceModels;

namespace Lurnyx.Services.Interfaces
{
    public interface ITrainingRatingService
    {
        // Create
        Task AddTrainingRatingAsync(int trainingId, int rating, string comments);

        // Read
        Task<TrainingRatingViewModel> GetTrainingRatingByIdAsync(int id);
        Task<List<TrainingRatingViewModel>> GetAllTrainingRatingsAsync();
        Task<List<TrainingRatingViewModel>> GetTrainingRatingsByTrainingIdAsync(int trainingId);
        Task<List<TrainingRatingViewModel>> GetTrainingRatingsByCurrentUser();
        // Update
        Task UpdateTrainingRatingAsync(int trainingId, int rating, string comments);

        // Delete
        Task DeleteTrainingRatingAsync(int id);
    }
}