using Lurnyx.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lurnyx.Data.Interfaces.Training
{
    public interface ITrainingRepository
    {
        IQueryable<Lurnyx.Data.Models.Training> GetTrainings();
        IQueryable<Lurnyx.Data.Models.Training> GetTrainingsWithDetails();
        Lurnyx.Data.Models.Training GetTrainingById(int id);
        Lurnyx.Data.Models.Training GetTrainingByIdWithDetails(int id);
        void AddTraining(Lurnyx.Data.Models.Training training);
        bool TrainingExists(string name);
        void UpdateTraining(Lurnyx.Data.Models.Training training);
        void DeleteTraining(int trainingId, int currentUserId);

    }
}