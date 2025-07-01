using Lurnyx.Data.Models;
using Lurnyx.Services.ServiceModels;

namespace Lurnyx.Services.Interfaces
{
    public interface IHomeService
    {
        // Read
        Task<List<TrainingViewModel>> GetTrainingBySearchQueryAsync(string searchQuery, string ratingFilter, string categoryFilter);

        Task<List<TrainingRatingViewModel>> GetRatingsBySearchQueryAsync(string searchQuery, string ratingFilter, string categoryFilter);
    }
}