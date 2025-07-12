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
        /// Checks if the current user matches the training status value.
        /// </summary>
        /// <param name="trainingId"></param>
        /// <param name="statusValue"></param>
        /// <returns></returns>
        Task<bool> CheckTrainingStatusAsync(int trainingId, TrainingProgressStatusValue statusValue);

        /// <summary>
        /// Checks if the current user has completed a specific training.
        /// </summary>
        /// <param name="trainingId"></param>
        /// <returns></returns>
        Task<bool> CheckTrainingCompletionAsync(int trainingId);

        /// <summary>
        /// Updates the status of a training to 'COMPLETED'.
        /// This method is responsible for the side effect of updating the database.
        /// </summary>
        /// <param name="trainingId">The ID of the training to mark as complete.</param>
        Task MarkTrainingAsCompleteAsync(int trainingId);

    }
}