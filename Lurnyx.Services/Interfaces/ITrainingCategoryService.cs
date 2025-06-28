using Lurnyx.Services.ServiceModels;

namespace Lurnyx.Services.Interfaces
{
    public interface ITrainingCategoryService
    {
        // Create
        Task AddTrainingCategory(TrainingCategoryViewModel model);

        List<TrainingCategoryViewModel> GetAllTrainingCategories();
        // Read
        TrainingCategoryViewModel GetTrainingCategoryById(int id);

        // Update
        Task UpdateTrainingCategory(TrainingCategoryViewModel model);

        // Delete
        void DeleteTrainingCategory(int id);

    }
}
