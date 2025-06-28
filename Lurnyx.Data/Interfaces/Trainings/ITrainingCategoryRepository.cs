using Lurnyx.Data.Models;

namespace Lurnyx.Data.Interfaces.Trainings
{
    public interface ITrainingCategoryRepository
    {

        // Create
        void AddTrainingCategory(TrainingCategory trainingCategory);

        // Read
        IQueryable<TrainingCategory> GetTrainingCategories();
        TrainingCategory GetTrainingCategoryById(int id);
        bool TrainingCategoryExists(string name);

        // Update
        void UpdateTrainingCategory(TrainingCategory trainingCategory);

        // Delete
        void DeleteTrainingCategory(int trainingCategoryId, int currentUserId);
    }
}
