using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Lurnyx.Data.Repositories
{
    public class TrainingRatingRepository : BaseRepository, ITrainingRatingRepository
    {
        public TrainingRatingRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        #region Create
        public async Task AddTrainingRatingAsync(TrainingRating trainingRating)
        {
            await this.GetDbSet<TrainingRating>().AddAsync(trainingRating);
        }
        #endregion

        #region Read
        public IQueryable<TrainingRating> GetTrainingRatings()
        {
            return this.GetDbSet<TrainingRating>()
                       .Where(tr => tr.DeletedAt == null);
        }

        public IQueryable<TrainingRating> GetTrainingRatingsWithDetails()
        {
            return this.GetDbSet<TrainingRating>()
                       .Where(tr => tr.DeletedAt == null)
                       .Include(tr => tr.Training);
        }

        public async Task<TrainingRating> GetTrainingRatingByIdAsync(int id)
        {
            var trainingRating = await this.GetDbSet<TrainingRating>()
                                            .Where(tr => tr.DeletedAt == null && tr.Id == id)
                                            .Include(tr => tr.Training)
                                            .FirstOrDefaultAsync();

            return trainingRating ?? throw new InvalidOperationException(Resources.Messages.Errors.RatingDoesNotExist);
        }

        public async Task<bool> TrainingRatingExists(int id)
         {
            return await this.GetDbSet<TrainingRating>()
                             .AnyAsync(tr => tr.Id == id && tr.DeletedAt == null);
        }
        #endregion

        #region Update
        public void UpdateTrainingRating(TrainingRating trainingRating)
        {
            this.GetDbSet<TrainingRating>().Update(trainingRating);
        }
        #endregion

        #region Delete
        public async Task DeleteTrainingRatingAsync(int trainingRatingId, int currentUserId)
        {
            var trainingRating = await this.GetDbSet<TrainingRating>()
                                           .FirstOrDefaultAsync(tr => tr.Id == trainingRatingId && tr.DeletedAt == null);

            if (trainingRating == null)
                throw new InvalidOperationException("Rating does not exist.");

            trainingRating.DeletedAt = DateTime.UtcNow;
            trainingRating.UpdatedAt = DateTime.UtcNow;
            trainingRating.UpdatedBy = currentUserId;
            trainingRating.DeletedBy = currentUserId;

            this.GetDbSet<TrainingRating>().Update(trainingRating);
        }
        #endregion
    }
}