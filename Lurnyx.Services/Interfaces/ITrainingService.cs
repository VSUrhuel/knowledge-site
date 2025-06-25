using Lurnyx.Services.ServiceModels;
using Lurnyx.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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