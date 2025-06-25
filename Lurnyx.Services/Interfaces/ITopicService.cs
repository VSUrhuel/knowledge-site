using Lurnyx.Services.ServiceModels;
using Lurnyx.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lurnyx.Services.Interfaces
{
    public interface ITopicService
    {
        void AddTopic(TopicViewModel model);
        void UpdateTopic(TopicViewModel model);
        void DeleteTopic(int id);
        TopicViewModel GetTopicById(int id);
        List<TopicViewModel> GetAllTopics();
        bool TopicExists(string title);
        TopicViewModel GetCreateViewModel();
    }
}