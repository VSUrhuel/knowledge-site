using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Lurnyx.Data.Repositories
{
    public class TopicRepository : BaseRepository, ITopicRepository
    {
        public TopicRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        #region Create
        public async Task AddTopicAsync(Topic topic)
        {
            await this.GetDbSet<Topic>().AddAsync(topic);
        }
        #endregion

        #region Read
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
                            .ThenInclude(tr => tr!.TrainingCategory)
                       .Include(t => t.ResourceMaterials); 
        }

        public async Task<Topic> GetTopicByIdAsync(int id)
        {
            return await this.GetDbSet<Topic>()
                       .FirstOrDefaultAsync(t => t.Id == id && t.DeletedAt == null)
                       ?? throw new InvalidOperationException(Resources.Messages.Errors.TopicDoesNotExist);
        }

        public async Task<Topic> GetTopicByIdWithDetailsAsync(int id)
        {
            return await this.GetDbSet<Topic>()
                       .Where(t => t.Id == id && t.DeletedAt == null)
                       .Include(t => t.CreatedByUser)
                       .Include(t => t.UpdatedByUser)
                       .Include(t => t.Training)
                            .ThenInclude(tr => tr!.TrainingCategory) 
                       .Include(t => t.ResourceMaterials) 
                       .FirstOrDefaultAsync()
                       ?? throw new InvalidOperationException(Resources.Messages.Errors.TopicDoesNotExist);
        }

        public async Task<bool> TopicExistsAsync(string title)
        {
            var searchTitle = title.ToUpper();
            return await this.GetDbSet<Topic>().AnyAsync(t => t.Title.ToUpper() == searchTitle && t.DeletedAt == null);
        }
        #endregion

        #region Update
        public void UpdateTopic(Topic topic)
        {
            this.GetDbSet<Topic>().Update(topic);
        }

        public async Task IncrementViewCountAsync(int topicId)
        {
            var topic = await GetTopicByIdAsync(topicId);
            if (topic != null)
            {
                topic.ViewCount++;
                this.UpdateTopic(topic);
            }
        }
        #endregion

        #region Delete
        public async Task DeleteTopicAsync(int topicId, int currentUserId)
        {
            var topic = await this.GetTopicByIdAsync(topicId);
            topic.DeletedAt = DateTime.UtcNow;
            topic.DeletedBy = currentUserId;
            topic.UpdatedAt = DateTime.UtcNow;
            topic.UpdatedBy = currentUserId;
            this.UpdateTopic(topic);
        }
        #endregion
    }
}
