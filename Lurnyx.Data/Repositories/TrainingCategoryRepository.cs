using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Training;
using Lurnyx.Data.Models;

namespace Lurnyx.Data.Repositories
{
    public class TrainingCategoryRepository : BaseRepository, ITrainingCategoryRepository
    {
        public TrainingCategoryRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        // All defensive logic and error handling are implemented in the service layer, not here.

        // Create
         public void AddTrainingCategory(TrainingCategory trainingCategory)
        {
            this.GetDbSet<TrainingCategory>().Add(trainingCategory);
        }

        // Read
        public IQueryable<TrainingCategory> GetTrainingCategories()
        {
            var trainingCategories = this.GetDbSet<TrainingCategory>();
            return trainingCategories.Where(tc => tc.DeletedAt == null);
        }

        public TrainingCategory GetTrainingCategoryById(int id)
        {
            return this.GetDbSet<TrainingCategory>().FirstOrDefault(tc => tc.Id == id && tc.DeletedAt == null) ?? throw new KeyNotFoundException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
        }

        public bool TrainingCategoryExists(string name)
        {
            return this.GetDbSet<TrainingCategory>().Any(tc => (tc.Name.ToLower()).Equals(name.ToLower()));
        }

        // Update
        public void UpdateTrainingCategory(TrainingCategory trainingCategory)
        {
            this.GetDbSet<TrainingCategory>().Update(trainingCategory);
        }

        // Delete
        public void DeleteTrainingCategory(int trainingCategoryId, int currentUserId)
        {
            var existingCategory = GetTrainingCategoryById(trainingCategoryId);
            existingCategory.UpdatedAt = DateTime.UtcNow;
            existingCategory.UpdatedBy = currentUserId;
            existingCategory.DeletedBy = currentUserId;
            existingCategory.DeletedAt = DateTime.UtcNow;
            this.GetDbSet<TrainingCategory>().Update(existingCategory);
        }
    }
}
