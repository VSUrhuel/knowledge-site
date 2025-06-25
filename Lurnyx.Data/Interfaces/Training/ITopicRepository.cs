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
        IQueryable<Topic> GetTopics(bool includeDetails = false);
        Topic GetTopicById(int id, bool includeDetails = false);
        void AddTopic(Topic topic);
        bool TopicExists(string title);
        void UpdateTopic(Topic topic);
        void DeleteTopic(int topicId, int currentUserId);
    }
}