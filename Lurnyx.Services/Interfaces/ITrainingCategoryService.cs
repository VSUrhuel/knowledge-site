using Lurnyx.Services.ServiceModels;

namespace Lurnyx.Services.Interfaces
{
    public interface ITrainingCategoryService
    {
        void AddTrainingCategory(TrainingCategoryViewModel model);
        void UpdateTrainingCategory(TrainingCategoryViewModel model);
        void DeleteTrainingCategory(int id);
        TrainingCategoryViewModel GetTrainingCategoryById(int id);
        List<TrainingCategoryViewModel> GetAllTrainingCategories();

    }
}
