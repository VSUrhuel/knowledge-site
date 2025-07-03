using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Models;

namespace Lurnyx.Services.Interfaces
{
    /// <summary>
    /// Defines the contract for the Home service, which handles public-facing queries.
    /// </summary>
    public interface IHomeService
    {
        /// <summary>
        /// Gets a paginated and filtered list of trainings for display on the home page.
        /// </summary>
        /// <param name="pageNumber">The current page number.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <param name="searchQuery">The text to search for in training titles.</param>
        /// <param name="ratingFilter">The minimum average rating.</param>
        /// <param name="categoryFilter">The name of the category to filter by.</param>
        /// <returns>A view model containing the paginated list of trainings and filter data.</returns>
        Task<PaginationTrainingsViewModel> GetPaginatedTrainingsAsync(
            int pageNumber, int pageSize, string searchQuery, string ratingFilter, string categoryFilter);

        /// <summary>
        /// Gets a paginated and filtered list of ratings for display on the ratings page.
        /// /// </summary>
        /// <param name="pageNumber">The current page number.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <param name="searchQuery">The text to search for in training titles.</param>
        /// <param name="ratingFilter">The minimum average rating.</param>
        /// <param name="categoryFilter">The name of the category to filter by.</param>
        /// <returns>A view model containing the paginated list of ratings and filter data.</returns>
        Task<PaginationTrainingRatingsViewModel> GetPaginatedRatingsAsync(
            int pageNumber, int pageSize, string searchQuery, string ratingFilter, string categoryFilter);

        Task<UserViewModel> GetCurrentUserDetailsAsync();
        Task UpdateUserDetailsAsync(UserViewModel model);
        Task UpdateUserProfilePhotoAsync(UserViewModel model);
    }
}
