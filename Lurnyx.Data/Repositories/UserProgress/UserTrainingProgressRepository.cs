using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Users;
using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Lurnyx.Data.Repositories.Users
{
    /// <summary>
    /// Repository for handling data operations for UserTrainingProgress entities.
    /// This repository inherits from BaseRepository as its entity is not soft-deletable.
    /// </summary>
    public class UserTrainingProgressRepository : BaseRepository, IUserTrainingProgressRepository
    {
        public UserTrainingProgressRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        #region Write Operations

        /// <inheritdoc />
        public async Task AddAsync(UserTrainingProgress progress, int currentUserId)
        {
            var now = DateTime.UtcNow;
            progress.CreatedBy = currentUserId;
            progress.CreatedAt = now;
            progress.UpdatedBy = currentUserId;
            progress.UpdatedAt = now;

            await this.GetDbSet<UserTrainingProgress>().AddAsync(progress);
        }

        /// <inheritdoc />
        public void Update(UserTrainingProgress progress, int currentUserId)
        {
            progress.UpdatedBy = currentUserId;
            progress.UpdatedAt = DateTime.UtcNow;

            this.GetDbSet<UserTrainingProgress>().Update(progress);
        }

        #endregion

        #region Read Operations

        /// <inheritdoc />
        public async Task<UserTrainingProgress?> GetTrainingProgressAsync(int userId, int trainingId)
        {
            return await this.GetDbSet<UserTrainingProgress>()
                             .AsNoTracking()
                             .FirstOrDefaultAsync(p => p.CreatedBy == userId && p.TrainingId == trainingId);
        }

        /// <inheritdoc />
        public async Task<List<UserTrainingProgress>> GetAllTrainingProgressAsync(int userId)
        {
            return await this.GetDbSet<UserTrainingProgress>()
                             .AsNoTracking()
                             .Where(p => p.CreatedBy == userId)
                             .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<UserTrainingProgress?> GetMostViewedTrainingProgressAsync(int userId)
        {
            return await this.GetDbSet<UserTrainingProgress>()
                             .AsNoTracking()
                             .Include(p => p.Training)
                             .Where(p => p.CreatedBy == userId)
                             .OrderByDescending(p => p.ViewCount)
                             .FirstOrDefaultAsync();
        }

        /// <inheritdoc />
        public async Task<List<UserTrainingProgress>> GetRecentTrainingProgressAsync(int userId, int count)
        {
            return await this.GetDbSet<UserTrainingProgress>()
                             .AsNoTracking()
                             .Include(p => p.Training)
                             .Where(p => p.CreatedBy == userId)
                             .OrderByDescending(p => p.LastAccessedAt)
                             .Take(count)
                             .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<List<DateTime>> GetTrainingActivityDatesAsync(int userId)
        {
            return await this.GetDbSet<UserTrainingProgress>()
                             .Where(p => p.CreatedBy == userId)
                             .Select(p => p.LastAccessedAt)
                             .ToListAsync();
        }

        #endregion
    }
}
