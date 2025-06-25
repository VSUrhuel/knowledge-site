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

        public IQueryable<Topic> GetTopics()
        {
            return this.GetDbSet<Topic>()
                          .Where(t => t.DeletedAt == null);
        }

        public IQueryable<Topic> GetTopicsWithDetails()
        {
            return this.GetDbSet<Topic>()
                       .Where(t => t.DeletedAt == null)
                       .Include(t => t.CreatedByUser)
                       .Include(t => t.UpdatedByUser)
                       .Include(t => t.Training)
                       .Include(t => t.Training!.TrainingCategory);
        }

        public Topic GetTopicById(int id)
        {
            return this.GetDbSet<Topic>()
                       .Where(t => t.Id == id && t.DeletedAt == null)
                       .FirstOrDefault() ?? throw new InvalidOperationException(Resources.Messages.Errors.TrainingDoesNotExist);
        }

        public Topic GetTopicByIdWithDetails(int id)
        {
            return this.GetDbSet<Topic>()
                       .Where(t => t.Id == id && t.DeletedAt == null)
                       .Include(t => t.CreatedByUser)
                       .Include(t => t.UpdatedByUser)
                       .Include(t => t.Training)
                       .Include(t => t.Training!.TrainingCategory)
                       .FirstOrDefault() ?? throw new InvalidOperationException(Resources.Messages.Errors.TrainingDoesNotExist);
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
            var topic = this.GetTopicByIdWithDetails(topicId);
            topic.DeletedAt = DateTime.UtcNow;
            topic.DeletedBy = currentUserId;
            topic.UpdatedAt = DateTime.UtcNow;
            topic.UpdatedBy = currentUserId;
            this.UpdateTopic(topic);
        }
    }
}