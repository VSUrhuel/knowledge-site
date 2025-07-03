using Lurnyx.Data.Models;
using Lurnyx.Services.ServiceModels;

namespace Lurnyx.Services.Interfaces
{
    /// <summary>
    /// Defines the contract for the service layer that handles business logic for Topics.
    /// </summary>
    public interface ITopicService
    {
        /// <summary>
        /// Creates a new topic for a specific training.
        /// </summary>
        /// <param name="model">The view model containing the new topic's data.</param>
        Task AddTopicAsync(TopicViewModel model);

        /// <summary>
        /// Retrieves a paginated list of all topics.
        /// </summary>
        /// <param name="pageNumber">The current page number.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <returns>A paginated list of <see cref="TopicViewModel"/>.</returns>
        Task<PaginatedList<TopicViewModel>> GetPaginatedTopicsAsync(int pageNumber, int pageSize);

        /// <summary>
        /// Prepares the view model required for the 'Create Topic' view.
        /// </summary>
        /// <param name="trainingId">The ID of the training this topic will belong to.</param>
        /// <returns>A new <see cref="TopicViewModel"/> pre-populated with necessary data.</returns>
        Task<TopicViewModel> GetCreateViewModelAsync(int trainingId);

        /// <summary>
        /// Retrieves a single topic by its unique identifier.
        /// </summary>
        /// <param name="id">The ID of the topic to retrieve.</param>
        /// <returns>A <see cref="TopicViewModel"/> representing the topic.</returns>
        Task<TopicViewModel> GetTopicByIdAsync(int id);

        /// <summary>
        /// Retrieves a list of all topics.
        /// </summary>
        /// <returns>A list of <see cref="TopicViewModel"/>.</returns>
        Task<List<TopicViewModel>> GetAllTopicsAsync();

        /// <summary>
        /// Checks if a topic with a specific title already exists within a given training.
        /// </summary>
        /// <param name="title">The title to check for.</param>
        /// <param name="trainingId">The ID of the parent training.</param>
        /// <returns>True if the topic exists; otherwise, false.</returns>
        Task<bool> TopicExistsAsync(string title, int trainingId);

        /// <summary>
        /// Retrieves all topics that belong to a specific training.
        /// </summary>
        /// <param name="trainingId">The ID of the parent training.</param>
        /// <returns>A list of <see cref="TopicViewModel"/> for the specified training.</returns>
        Task<List<TopicViewModel>> GetTopicsByTrainingIdAsync(int trainingId);

        /// <summary>
        /// Updates a topic's properties and manages its associated resource files (add/delete).
        /// </summary>
        /// <param name="model">The view model containing the topic data and file modifications.</param>
        Task UpdateTopicAndResourcesAsync(TopicViewModel model);

        /// <summary>
        /// Increments the view count of a specific topic.
        /// </summary>
        /// <param name="topicId">The ID of the topic to update.</param>
        Task IncrementViewCountAsync(int topicId);

        /// <summary>
        /// Deletes a topic and its associated resource materials.
        /// </summary>
        /// <param name="id">The ID of the topic to delete.</param>
        Task DeleteTopicAsync(int id);
    }
}
