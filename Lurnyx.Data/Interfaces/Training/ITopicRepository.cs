using Lurnyx.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lurnyx.Data.Interfaces.Training
{
    public interface ITopicRepository
    {
        IQueryable<Topic> GetTopics();
        IQueryable<Topic> GetTopicsWithDetails();
        Topic GetTopicById(int id);
        Topic GetTopicByIdWithDetails(int id);
        void AddTopic(Topic topic);
        bool TopicExists(string title);
        void UpdateTopic(Topic topic);
        void DeleteTopic(int topicId, int currentUserId);
    }
}