using Lurnyx.Data.Models;

namespace Lurnyx.Data.Interfaces.Users
{
    /// <summary>
    /// Defines the contract for the user repository.
    // It inherits common CRUD operations from IRepository<T> and adds specific methods for User.
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        /// <summary>
        /// Gets a paginated list of users.
        /// </summary>
        /// <param name="pageNumber">The current page number.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <returns>A paginated list of users.</returns>
        Task<PaginatedList<User>> GetPaginatedAsync(int pageNumber, int pageSize);
        
        /// <summary>
        /// Retrieves a user by their email address.
        /// </summary>
        /// <param name="email">The email address to search for.</param>
        /// <returns>The user entity if found; otherwise, null.</returns>
        Task<User?> GetByEmailAsync(string email);
    }
}
