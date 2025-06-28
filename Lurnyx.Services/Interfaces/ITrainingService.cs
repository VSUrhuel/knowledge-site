using Lurnyx.Services.ServiceModels;

namespace Lurnyx.Services.Interfaces
{
    public interface ITrainingService
    {
        // Create
        Task AddTrainingAsync(TrainingViewModel model);

        // Read
        Task<TrainingViewModel> GetTrainingByIdAsync(int id);
        Task<List<TrainingViewModel>> GetAllTrainingsAsync();
        Task<TrainingViewModel> GetCreateViewModelAsync();

        // Update
        Task UpdateTrainingAsync(TrainingViewModel model);
        Task IncrementViewCountAsync(int trainingId);

        // Delete
        Task DeleteTrainingAsync(int id);
    }
}
