using Lurnyx.Data.Models;

namespace Lurnyx.Data.Interfaces.Trainings
{
    /// <summary>
    /// Defines the contract for the topic repository.
    /// Inherits common CRUD operations and adds specific methods for Topic.
    /// </summary>
    public interface ITopicRepository : IRepository<Topic>
    {
        /// <summary>
        /// Gets a paginated list of topics with their details.
        /// </summary>
        /// <param name="pageNumber">The current page number.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <returns>A paginated list of topics.</returns>
        Task<PaginatedList<Topic>> GetPaginatedWithDetailsAsync(int pageNumber, int pageSize);

        /// <summary>
        /// Gets all non-deleted topics with their associated details eagerly loaded.
        /// </summary>
        Task<List<Topic>> GetAllWithDetailsAsync();

        /// <summary>
        /// Gets a single topic by its ID with its associated details eagerly loaded.
        /// </summary>
        Task<Topic> GetByIdWithDetailsAsync(int id);

        /// <summary>
        /// Increments the view count for a specific topic.
        /// </summary>
        Task IncrementViewCountAsync(int topicId, int currentUserId);
    }
}
