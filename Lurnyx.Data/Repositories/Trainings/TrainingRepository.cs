using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Lurnyx.Data.Repositories
{
    /// <summary>
    /// Repository for handling data operations for Training entities.
    /// Inherits from the generic Repository<T> to get common CRUD functionality.
    /// </summary>
    public class TrainingRepository : Repository<Training>, ITrainingRepository
    {
        public TrainingRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        /// <summary>
        /// Private helper method to create a base query with all necessary includes.
        /// </summary>
        private IQueryable<Training> GetQueryWithDetails()
        {
            return this.GetDbSet<Training>()
                       .Where(t => t.DeletedAt == null)
                       .Include(t => t.TrainingCategory)
                       .Include(t => t.Topics!.Where(topic => topic.DeletedAt == null))
                       .Include(t => t.Ratings!.Where(rating => rating.DeletedAt == null))
                       .Include(t => t.CreatedByUser)
                       .Include(t => t.UpdatedByUser)
                       .AsNoTracking(); // Use AsNoTracking for read-only queries to improve performance.
        }

        /// <inheritdoc />
        public async Task<PaginatedList<Training>> GetPaginatedAndFilteredWithDetailsAsync(
        int pageNumber, int pageSize, string searchQuery, int? categoryId, int? rating)
        {
            var query = GetQueryWithDetails();

            // Apply search query filter
            if (!string.IsNullOrEmpty(searchQuery))
            {
                query = query.Where(t => t.Title.Contains(searchQuery));
            }

            // Apply category filter using the ID
            if (categoryId.HasValue)
            {
                query = query.Where(t => t.TrainingCategoryId == categoryId.Value);
            }

            // Apply rating filter by calculating the average from the navigation property
            if (rating.HasValue)
            {
                query = query.Where(t => t.Ratings!.Any() && t.Ratings!.Average(r => r.Rating) >= rating.Value);
            }

            query = query.OrderByDescending(t => t.UpdatedAt);

            return await PaginatedList<Training>.CreateAsync(query, pageNumber, pageSize);
        }

        /// <inheritdoc />
        public async Task<Training> GetByIdWithDetailsAsync(int id)
        {
            var training = await GetQueryWithDetails()
                           .FirstOrDefaultAsync(t => t.Id == id);

            return training ?? throw new KeyNotFoundException(Resources.Messages.Errors.TrainingDoesNotExist);
        }

        /// <inheritdoc />
        public async Task<List<Training>> GetSuggestedTrainingsForUserAsync(int userId, int count)
        {
            // Get IDs of trainings the user has already started or completed
            var startedTrainingIds = await this.Context.Set<UserTrainingProgress>()
                                                   .Where(p => p.CreatedBy == userId)
                                                   .Select(p => p.TrainingId)
                                                   .ToListAsync();

            // Find top-rated trainings that are NOT in the user's progress list
            return await GetQueryWithDetails()
                                .Where(t => !startedTrainingIds.Contains(t.Id))
                                .OrderByDescending(t => t.Ratings!.Any() ? t.Ratings!.Average(r => r.Rating) : 0)
                                .ThenByDescending(t => t.ViewCount)
                                .Take(count)
                                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task IncrementViewCountAsync(int trainingId, int currentUserId)
        {
            // Use 'base' to call the generic repository's GetByIdAsync method.
            var training = await base.GetByIdAsync(trainingId);
            training.ViewCount++;
            // Use 'base' to call the generic repository's Update method.
            base.Update(training, currentUserId);
        }

    }
}
