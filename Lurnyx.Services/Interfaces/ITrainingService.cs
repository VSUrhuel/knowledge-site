using Lurnyx.Services.ServiceModels;

namespace Lurnyx.Services.Interfaces
{
    public interface ITrainingService
    {
        void AddTraining(TrainingViewModel model);
        void UpdateTraining(TrainingViewModel model);
        void DeleteTraining(int id);
        TrainingViewModel GetTrainingById(int id);
        List<TrainingViewModel> GetAllTrainings();
        TrainingViewModel GetCreateViewModel();
    }
}