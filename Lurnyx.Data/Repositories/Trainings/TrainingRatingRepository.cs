using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Lurnyx.Data.Repositories
{
    /// <summary>
    /// Repository for handling data operations for TrainingRating entities.
    /// Inherits from the generic Repository<T> to get common CRUD functionality.
    /// </summary>
    public class TrainingRatingRepository : Repository<TrainingRating>, ITrainingRatingRepository
    {
        public TrainingRatingRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        /// <summary>
        /// Private helper method to create a base query with all necessary includes.
        /// </summary>
        private IQueryable<TrainingRating> GetQueryWithDetails()
        {
            return this.GetDbSet<TrainingRating>()
                        .Where(tr => tr.DeletedAt == null)
                        .Include(tr => tr.Training)
                            .ThenInclude(tr => tr!.TrainingCategory)
                        .Include(tr => tr.CreatedByUser)
                        .Include(tr => tr.UpdatedByUser)
                        .AsNoTracking(); // Use AsNoTracking for read-only queries to improve performance.
        }

        /// <inheritdoc />
        public async Task<PaginatedList<TrainingRating>> GetPaginatedAndFilteredWithDetailsAsync(int pageNumber, int pageSize, string searchQuery, string ratingFilter, string categoryFilter, int currentUserId)
        {
            var query = GetQueryWithDetails();

            // Apply filters at the database level
            if (!string.IsNullOrEmpty(searchQuery))
            {
                query = query.Where(tr => tr.Training!.Title.Contains(searchQuery));
            }

            if (!string.IsNullOrEmpty(ratingFilter) && int.TryParse(ratingFilter, out var minRating))
            {
                query = query.Where(tr => tr.Rating >= minRating);
            }

            if (!string.IsNullOrEmpty(categoryFilter))
            {
                query = query.Where(tr => tr.Training!.TrainingCategory != null && tr.Training.TrainingCategory.Name == categoryFilter);
            }

            if (currentUserId > 0)
            {
                query = query.Where(tr => tr.UpdatedBy == currentUserId);
            }

            return await PaginatedList<TrainingRating>.CreateAsync(query, pageNumber, pageSize);
        }

        /// <inheritdoc />
        public async Task<List<TrainingRating>> GetAllWithDetailsAsync()
        {
            return await this.GetQueryWithDetails().ToListAsync();
        }

        /// <inheritdoc />
        public async Task<TrainingRating> GetByIdWithDetailsAsync(int id)
        {
            var trainingRating = await GetQueryWithDetails()
                                            .FirstOrDefaultAsync(tr => tr.Id == id);
            return trainingRating ?? throw new InvalidOperationException(Resources.Messages.Errors.RatingDoesNotExist);
        }
    }
}