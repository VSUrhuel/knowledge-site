using Lurnyx.Data.Models;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.Services.Interfaces.Users
{
    /// <summary>
    /// Defines the contract for the service layer that handles business logic for User Training Progress.
    /// </summary>
    public interface IUserTrainingProgressService
    {
        /// <summary>
        /// Records the training progress for the current user.
        /// </summary>
        /// <param name="trainingId">The ID of the training.</param>
        /// <param name="statusValue">The status of the training progress.</param>
        Task RecordTrainingProgressAsync(int trainingId, TrainingProgressStatusValue statusValue);

        /// <summary>
        /// Retrieves the training progress for a specific training by the current user.
        /// </summary>
        Task<UserTrainingProgress> GetTrainingProgressAsync(int userId, int trainingId);

        /// <summary>
        /// Retrieves all training progress records for the current user.
        /// </summary>
        Task<List<UserTrainingProgress>> GetAllTrainingProgressAsync(int userId);

        /// <summary>
        /// Checks if the current user has started a specific training.
        /// </summary>
        /// <param name="trainingId">The ID of the training to check.</param>
        /// <returns>True if the user has started the training, otherwise false.</returns>
        Task<bool> HasUserStartedTrainingAsync(int trainingId);

    }
}