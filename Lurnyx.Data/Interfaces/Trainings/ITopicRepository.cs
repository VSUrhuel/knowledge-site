using Lurnyx.Data.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Lurnyx.Data.Interfaces.Trainings
{
    public interface ITopicRepository
    {
        // Create
        Task AddTopicAsync(Topic topic);

        // Read
        IQueryable<Topic> GetTopics();
        IQueryable<Topic> GetTopicsWithDetails();
        Task<Topic> GetTopicByIdAsync(int id);
        Task<Topic> GetTopicByIdWithDetailsAsync(int id);
        Task<bool> TopicExistsAsync(string title);

        // Update
        void UpdateTopic(Topic topic);
        Task IncrementViewCountAsync(int topicId);

        // Delete
        Task DeleteTopicAsync(int topicId, int currentUserId);
    }
}
