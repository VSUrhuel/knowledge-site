using Lurnyx.Data.Models;

namespace Lurnyx.Data.Interfaces.Trainings
{
     /// <summary>
    /// Defines the contract for the training rating repository.
    /// Inherits common CRUD operations and adds specific methods for TrainingRating.
    /// </summary>
    public interface ITrainingRatingRepository : IRepository<TrainingRating>
    {
        /// <summary>
        /// Gets a paginated and filtered list of training ratings with their details.
        /// </summary>
        /// <param name="pageNumber">The current page number.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <param name="searchQuery">The text to search for in training titles.</param>
        /// <param name="ratingFilter">The minimum average rating.</param>
        /// <param name="categoryFilter">The name of the category to filter by.</param>
        /// <param name="currentUserId">The ID of the current user</param>
        /// <returns>A paginated list of training ratings.</returns>
        Task<PaginatedList<TrainingRating>> GetPaginatedAndFilteredWithDetailsAsync(
            int pageNumber, int pageSize, string searchQuery, string ratingFilter, string categoryFilter, int currentUserId);

        /// <summary>
        /// Gets all non-deleted training ratings with their associated details eagerly loaded.
        /// </summary>
        Task<List<TrainingRating>> GetAllWithDetailsAsync();

        /// <summary>
        /// Gets a single training rating by its ID with its associated details eagerly loaded.
        /// </summary>
        /// <param name="id">The ID of the training rating.</param>
        Task<TrainingRating> GetByIdWithDetailsAsync(int id);
        
    }
}   