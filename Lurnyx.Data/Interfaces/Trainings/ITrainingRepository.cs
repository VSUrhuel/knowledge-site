using Lurnyx.Data.Models;

namespace Lurnyx.Data.Interfaces.Trainings
{
    public interface ITrainingRepository
    {
        // Create
        Task AddTrainingAsync(Training training);

        // Read
        IQueryable<Training> GetTrainings();
        IQueryable<Training> GetTrainingsWithDetails();
        Task<Training> GetTrainingByIdAsync(int id);
        Task<Training> GetTrainingByIdWithDetailsAsync(int id);
        Task<bool> TrainingExistsAsync(string name);

        // Update

        // Update is only a synchronous operation in EF Core.
        void UpdateTraining(Training training); 
        Task IncrementViewCountAsync(int trainingId);
        
        // Delete
        Task DeleteTrainingAsync(int trainingId, int currentUserId);
    }
}
