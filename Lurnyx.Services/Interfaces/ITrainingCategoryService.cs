using Lurnyx.Services.ServiceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lurnyx.Services.Interfaces
{
    internal interface ITrainingCategoryService
    {
        void AddTrainingCategory(TrainingCategoryViewModel model);
        void UpdateTrainingCategory(TrainingCategoryViewModel model);
        void DeleteTrainingCategory(int id);
        TrainingCategoryViewModel GetTrainingCategoryById(int id);
        List<TrainingCategoryViewModel> GetAllTrainingCategories();

    }
}
