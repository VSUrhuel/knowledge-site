using Lurnyx.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.Services.Interfaces.Users
{   /// <summary>
    /// Defines the contract for the service layer that handles business logic for User Topic Progress.
    /// </summary>

    public interface IUserTopicProgressService
    {
        /// <summary>
        /// Records the topic progress for the current user.
        /// </summary>
        /// <param name="topicId">The ID of the topic.</param>
        /// <param name="statusValue">The status of the topic progress.</param>
        Task RecordTopicProgressAsync(int topicId, TopicProgressStatusValue statusValue);


        /// <summary>
        /// Retrieves the topic progress for a specific training by the current user.
        /// </summary>
        Task<UserTopicProgress> GetTopicProgressAsync(int userId, int topicId);

        /// <summary>
        /// Checks if the current user has started a specific topic.
        /// </summary>
        /// <param name="topicId">The ID of the topic to check.</param>
        /// <returns>True if the user has started the training, otherwise false.</returns>
        Task<bool> HasUserStartedTopicAsync(int topicId);

        Task ViewTopicsAsync(int trainingId);
    }
}
