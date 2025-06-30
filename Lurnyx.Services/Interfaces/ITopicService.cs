using Lurnyx.Services.ServiceModels;

namespace Lurnyx.Services.Interfaces
{
    public interface ITopicService
    {
        // Create
        Task AddTopicAsync(TopicViewModel model);
        Task<TopicViewModel> GetCreateViewModelAsync();

        // Read
        Task<TopicViewModel> GetTopicByIdAsync(int id);
        Task<List<TopicViewModel>> GetAllTopicsAsync();
        Task<bool> TopicExistsAsync(string title);
        Task<List<TopicViewModel>> GetTopicsByTrainingIdAsync(int trainingId);

        // Update
        Task UpdateTopicAsync(TopicViewModel model);
        Task IncrementViewCountAsync(int topicId);

        // Delete
        Task DeleteTopicAsync(int id);
    }
}
