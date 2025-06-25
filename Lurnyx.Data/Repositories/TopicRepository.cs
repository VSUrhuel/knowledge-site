using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Training;
using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lurnyx.Data.Repositories
{
    public class TopicRepository : BaseRepository, ITopicRepository
    {
        public TopicRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public IQueryable<Topic> GetTopics(bool includeDetails = false)
        {
            if (includeDetails)
            {
                return this.GetDbSet<Topic>()
                           .Where(t => t.DeletedAt == null)
                           .Include(t => t.CreatedByUser)
                           .Include(t => t.UpdatedByUser)
                           .Include(t => t.Training)
                           .Include(t => t.Training!.TrainingCategory);
            }
            else
            {
                return this.GetDbSet<Topic>()
                           .Where(t => t.DeletedAt == null);
            }
        }

        public Topic GetTopicById(int id, bool includeDetails = false)
        {
            var query = this.GetDbSet<Topic>().Where(t => (t.Id == id && t.DeletedAt == null));

            if (includeDetails)
            {
                query = query.Include(t => t.CreatedByUser)
                             .Include(t => t.UpdatedByUser)
                             .Include(t => t.Training)
                             .Include(t => t.Training!.TrainingCategory);
            }

            return query.FirstOrDefault() ?? throw new KeyNotFoundException("Topic does not exist.");
        }

        public void AddTopic(Topic topic)
        {
            this.GetDbSet<Topic>().Add(topic);
        }

        public bool TopicExists(string title)
        {
            return this.GetDbSet<Topic>().Any(t => (t.Title.ToLower()).Equals(title.ToLower()));
        }

        public void UpdateTopic(Topic topic)
        {
            this.GetDbSet<Topic>().Update(topic);
        }

        public void DeleteTopic(int topicId, int currentUserId)
        {
            var topic = this.GetTopicById(topicId, true);
            topic.DeletedAt = DateTime.UtcNow;
            topic.DeletedBy = currentUserId;
            topic.UpdatedAt = DateTime.UtcNow;
            topic.UpdatedBy = currentUserId;
            this.UpdateTopic(topic);
        }
    }
}