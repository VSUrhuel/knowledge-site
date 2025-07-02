using Lurnyx.Data.Models;
using Lurnyx.Services.ServiceModels;

namespace Lurnyx.Services.Interfaces
{
    /// <summary>
    /// Defines the contract for the service layer that handles business logic for Trainings.
    /// </summary>
    public interface ITrainingService
    {
        /// <summary>
        /// Creates a new training.
        /// </summary>
        /// <param name="model">The view model containing the new training's data.</param>
        Task AddTrainingAsync(TrainingViewModel model);

        /// <summary>
        /// Retrieves a paginated list of all trainings with their details for the admin panel.
        /// </summary>
        /// <param name="pageNumber">The current page number.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <returns>A paginated list of training view models.</returns>
        Task<PaginatedList<TrainingViewModel>> GetPaginatedTrainingsAsync(int pageNumber, int pageSize);

        /// <summary>
        /// Retrieves a single training by its unique identifier, including its details.
        /// </summary>
        /// <param name="id">The ID of the training to retrieve.</param>
        /// <returns>A <see cref="TrainingViewModel"/> representing the training.</returns>
        Task<TrainingViewModel> GetTrainingByIdAsync(int id);

        /// <summary>
        /// Retrieves a list of all trainings with their details.
        /// </summary>
        /// <returns>A list of <see cref="TrainingViewModel"/>.</returns>
        Task<List<TrainingViewModel>> GetAllTrainingsAsync();

        /// <summary>
        /// Prepares the view model required for the 'Create Training' view, including a list of categories.
        /// </summary>
        /// <returns>A new <see cref="TrainingViewModel"/> pre-populated with necessary data.</returns>
        Task<TrainingViewModel> GetCreateViewModelAsync();

        /// <summary>
        /// Updates an existing training.
        /// </summary>
        /// <param name="model">The view model containing the updated training data.</param>
        Task UpdateTrainingAsync(TrainingViewModel model);

        /// <summary>
        /// Increments the view count of a specific training.
        /// </summary>
        /// <param name="trainingId">The ID of the training to update.</param>
        Task IncrementViewCountAsync(int trainingId);

        /// <summary>
        /// Deletes a training and all of its associated topics and resource materials.
        /// </summary>
        /// <param name="id">The ID of the training to delete.</param>
        Task DeleteTrainingAsync(int id);
    }
}
