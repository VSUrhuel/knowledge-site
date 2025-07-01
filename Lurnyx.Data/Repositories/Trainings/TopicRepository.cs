using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Lurnyx.Data.Repositories
{
    /// <summary>
    /// Repository for handling data operations for Topic entities.
    /// Inherits from the generic Repository<T> to get common CRUD functionality.
    /// </summary>
    public class TopicRepository : Repository<Topic>, ITopicRepository
    {
        public TopicRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        /// <summary>
        /// Private helper method to create a base query with all necessary includes.
        /// This avoids repeating the Include statements and improves performance with AsNoTracking.
        /// </summary>
        private IQueryable<Topic> GetQueryWithDetails()
        {
            return this.GetDbSet<Topic>()
                       .Where(t => t.DeletedAt == null)
                       .Include(t => t.Training)
                            .ThenInclude(tr => tr!.TrainingCategory)
                       .Include(t => t.ResourceMaterials!.Where(rm => rm.DeletedAt == null))
                       .Include(t => t.CreatedByUser)
                       .Include(t => t.UpdatedByUser)
                       .AsNoTracking();
        }

        /// <inheritdoc />
        public async Task<PaginatedList<Topic>> GetPaginatedWithDetailsAsync(int pageNumber, int pageSize)
        {
            var query = GetQueryWithDetails();
            return await PaginatedList<Topic>.CreateAsync(query, pageNumber, pageSize);
        }

        /// <inheritdoc />
        public async Task<List<Topic>> GetAllWithDetailsAsync()
        {
            return await GetQueryWithDetails().ToListAsync();
        }

        /// <inheritdoc />
        public async Task<Topic> GetByIdWithDetailsAsync(int id)
        {
            var topic = await GetQueryWithDetails()
                       .FirstOrDefaultAsync(t => t.Id == id);

            return topic ?? throw new KeyNotFoundException(Resources.Messages.Errors.TopicDoesNotExist);
        }

        /// <inheritdoc />
        public async Task IncrementViewCountAsync(int topicId, int currentUserId)
        {
            var topic = await base.GetByIdAsync(topicId);
            topic.ViewCount++;
            base.Update(topic, currentUserId);
        }
    }
}
