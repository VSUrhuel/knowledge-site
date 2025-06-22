using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Training;
using Lurnyx.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lurnyx.Data.Repositories
{
    public class TrainingCategoryRepository : BaseRepository, ITrainingCategoryRepository
    {
        public TrainingCategoryRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public IQueryable<TrainingCategory> GetTrainingCategories()
        {
            var trainingCategories = this.GetDbSet<TrainingCategory>();
            return trainingCategories.Where(tc => tc.DeletedAt == null);
        }

        public TrainingCategory GetTrainingCategoryById(int id)
        {
            var trainingCategory = this.GetDbSet<TrainingCategory>().FirstOrDefault(tc => tc.Id == id) ?? throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            return trainingCategory;
        }

        public void AddTrainingCategory(TrainingCategory trainingCategory)
        {
            this.GetDbSet<TrainingCategory>().Add(trainingCategory);
        }

        public bool TrainingCategoryExists(string name)
        {
            return this.GetDbSet<TrainingCategory>().Any(tc => (tc.Name.ToLower()).Equals(name.ToLower()));
        }

        public void UpdateTrainingCategory(TrainingCategory trainingCategory)
        {
            var existingCategory = this.GetDbSet<TrainingCategory>().FirstOrDefault(tc => tc.Id == trainingCategory.Id);
            if (existingCategory != null)
            {
                this.GetDbSet<TrainingCategory>().Update(trainingCategory);
            }
            else
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }
        }

        public void DeleteTrainingCategory(int trainingCategoryId, int currentUserId)
        {
            var existingCategory = GetTrainingCategoryById(trainingCategoryId);
            var userDeletedBy = this.GetDbSet<User>().FirstOrDefault(u => u.Id == currentUserId);
            if (existingCategory != null)
            {
                existingCategory.DeletedAt = DateTime.UtcNow;
                existingCategory.DeletedBy = currentUserId;
                existingCategory.DeletedByUser = userDeletedBy;
            }
        }
    }
}
