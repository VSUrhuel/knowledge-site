using Lurnyx.Services.ServiceModels;
using Lurnyx.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
