using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Lurnyx.Data.Repositories
{
    /// <summary>
    /// Repository for handling data operations for TrainingCategory entities.
    /// Inherits from the generic Repository<T> to get common CRUD functionality.
    /// </summary>
    public class TrainingCategoryRepository : Repository<TrainingCategory>, ITrainingCategoryRepository
    {
        public TrainingCategoryRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        /// <summary>
        /// Private helper method to create a base query with all necessary includes.
        /// This avoids repeating the Include statements.
        /// </summary>
        private IQueryable<TrainingCategory> GetQueryWithDetails()
        {
            return this.GetDbSet<TrainingCategory>()
                       .Where(t => t.DeletedAt == null)
                       .Include(tc => tc.Trainings!.Where(t => t.DeletedAt == null))
                            .ThenInclude(t => t.Topics!.Where(tp => tp.DeletedAt == null))
                       .AsNoTracking(); // Use AsNoTracking for read-only queries to improve performance.
        }

        /// <inheritdoc />
        public async Task<PaginatedList<TrainingCategory>> GetPaginatedWithDetailsAsync(int pageNumber, int pageSize)
        {
            var query = GetQueryWithDetails();
            return await PaginatedList<TrainingCategory>.CreateAsync(query, pageNumber, pageSize);
        }

        /// <inheritdoc />
        public async Task<List<TrainingCategory>> GetAllWithDetailsAsync()
        {
            return await GetQueryWithDetails().ToListAsync();
        }

        /// <inheritdoc />
        public async Task<TrainingCategory> GetByIdWithDetailsAsync(int id)
        {
            var category = await GetQueryWithDetails()
                           .FirstOrDefaultAsync(t => t.Id == id);
            
            return category ?? throw new KeyNotFoundException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
        }
    }
}
