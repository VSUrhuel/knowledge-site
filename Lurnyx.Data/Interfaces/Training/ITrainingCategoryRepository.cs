using Lurnyx.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lurnyx.Data.Interfaces.Training
{
    public interface ITrainingCategoryRepository
    {
        IQueryable<TrainingCategory> GetTrainingCategories();
        TrainingCategory GetTrainingCategoryById(int id);
        void AddTrainingCategory(TrainingCategory trainingCategory);
        bool TrainingCategoryExists(string name);
        void UpdateTrainingCategory(TrainingCategory trainingCategory);
        void DeleteTrainingCategory(TrainingCategory trainingCategory, int currentUserId);
    }
}
