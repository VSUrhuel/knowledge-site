using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Lurnyx.Data.Repositories
{
    public class TrainingRepository : BaseRepository, ITrainingRepository
    {
        public TrainingRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        #region Create
        public async Task AddTrainingAsync(Training training)
        {
            await this.GetDbSet<Training>().AddAsync(training);
        }
        #endregion

        #region Read
        public IQueryable<Training> GetTrainings()
        {
            return this.GetDbSet<Training>()
                           .Where(t => t.DeletedAt == null);
        }

        public IQueryable<Training> GetTrainingsWithDetails()
        {
            return this.GetDbSet<Training>()
                           .Where(t => t.DeletedAt == null)
                           .Include(t => t.TrainingCategory)
                           .Include(t => t.Topics)
                           .Include(t => t.Ratings) 
                           .Include(t => t.CreatedByUser)
                           .Include(t => t.UpdatedByUser);
        }

        public async Task<Training> GetTrainingByIdAsync(int id)
        {
            var training = await this.GetDbSet<Training>()
                           .FirstOrDefaultAsync(t => t.Id == id && t.DeletedAt == null);
            
            return training ?? throw new InvalidOperationException(Resources.Messages.Errors.TrainingDoesNotExist);
        }

        public async Task<Training> GetTrainingByIdWithDetailsAsync(int id)
        {
            var training = await this.GetDbSet<Training>()
                           .Where(t => t.Id == id && t.DeletedAt == null)
                           .Include(t => t.TrainingCategory)
                           .Include(t => t.Topics)
                           .Include(t => t.Ratings) 
                           .Include(t => t.CreatedByUser)
                           .Include(t => t.UpdatedByUser)
                           .FirstOrDefaultAsync();

            return training ?? throw new InvalidOperationException(Resources.Messages.Errors.TrainingDoesNotExist);
        }

         public async Task<bool> TrainingExistsAsync(string title)
        {
            var searchTitle = title.ToUpper();
            return await this.GetDbSet<Training>()
                       .AnyAsync(t => t.DeletedAt == null && t.Title.ToUpper() == searchTitle);
        }
        #endregion

        #region Update
        public void UpdateTraining(Training training)
        {
            this.GetDbSet<Training>().Update(training);
        }

        public async Task IncrementViewCountAsync(int trainingId)
        {
            var training = await GetTrainingByIdAsync(trainingId);
            if (training != null)
            {
                training.ViewCount++;
                this.UpdateTraining(training);
            }
        }
        #endregion

        #region Delete
        public async Task DeleteTrainingAsync(int trainingId, int currentUserId)
        {
            var existingTraining = await GetTrainingByIdAsync(trainingId);
            existingTraining.DeletedBy = currentUserId;
            existingTraining.DeletedAt = DateTime.UtcNow;
            existingTraining.UpdatedBy = currentUserId;
            existingTraining.UpdatedAt = DateTime.UtcNow;
            this.UpdateTraining(existingTraining);
        }
        #endregion
    }
}
