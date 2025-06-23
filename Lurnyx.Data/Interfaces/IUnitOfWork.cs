using Microsoft.EntityFrameworkCore;

namespace Lurnyx.Data.Interfaces
{
    /// <summary>
    /// Unit of Work Interface
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Gets the database context
        /// </summary>
        /// <value>
        /// The database.
        /// </value>
        DbContext Database { get; }

        object GetDbSet<T>();

        /// <summary>
        /// Saves the changes to database
        /// </summary>
        void SaveChanges();
    }
}
