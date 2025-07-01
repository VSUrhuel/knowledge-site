using Lurnyx.Data.Models;

namespace Lurnyx.Data.Interfaces.Trainings
{
    /// <summary>
    /// Defines the contract for the training repository.
    /// Inherits common CRUD operations and adds specific methods for Training.
    /// </summary>
    public interface ITrainingRepository : IRepository<Training>
    {
        /// <summary>
        /// Gets a paginated and filtered list of trainings with their details.
        /// </summary>
        /// <param name="pageNumber">The current page number.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <param name="searchQuery">The text to search for in training titles.</param>
        /// <param name="ratingFilter">The minimum average rating.</param>
        /// <param name="categoryFilter">The name of the category to filter by.</param>
        /// <returns>A paginated list of trainings.</returns>
        Task<PaginatedList<Training>> GetPaginatedAndFilteredWithDetailsAsync(
            int pageNumber, int pageSize, string searchQuery, string ratingFilter, string categoryFilter);

        /// <summary>
        /// Gets all non-deleted trainings with their associated details eagerly loaded.
        /// </summary>
        Task<List<Training>> GetAllWithDetailsAsync();

        /// <summary>
        /// Gets a single training by its ID with its associated details eagerly loaded.
        /// </summary>
        Task<Training> GetByIdWithDetailsAsync(int id);
            
        /// <summary>
        /// Increments the view count for a specific training.
        /// </summary>
        Task IncrementViewCountAsync(int trainingId, int currentUserId);
    }
}
