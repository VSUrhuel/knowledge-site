using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Lurnyx.Resources.Constants;
using Lurnyx.Resources.Helpers;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Lurnyx.Services.Services
{
    public class HomeService : IHomeService
    {
        #region Fields and Constructor
        private readonly ITrainingRepository _trainingRepository;
        private readonly ITrainingRatingRepository _trainingRatingRepository;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorageService _fileStorageService;
        private readonly int _currentUserId;


        public HomeService(
            ITrainingRepository trainingRepository,
            ITrainingRatingRepository trainingRatingRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IFileStorageService fileStorageService)
        {
            _trainingRepository = trainingRepository ?? throw new ArgumentNullException(nameof(trainingRepository));
            _trainingRatingRepository = trainingRatingRepository ?? throw new ArgumentNullException(nameof(trainingRatingRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            _fileStorageService = fileStorageService ?? throw new ArgumentNullException(nameof(fileStorageService));
            _currentUserId = GetCurrentUserId();
        }
        #endregion

        #region Read
        public async Task<List<TrainingViewModel>> GetTrainingBySearchQueryAsync(
        string searchQuery, string ratingFilter, string categoryFilter)
        {
            var query = _trainingRepository.GetTrainingsWithDetails();

            // Apply filters at the database level
            if (!string.IsNullOrEmpty(searchQuery))
                query = query.Where(t => t.Title.Contains(searchQuery));

            if (!string.IsNullOrEmpty(ratingFilter) && int.TryParse(ratingFilter, out int minRating))
                query = query.Where(t => t.Ratings.Average(r => r.Rating) >= minRating);

            if (!string.IsNullOrEmpty(categoryFilter))
                query = query.Where(t => t.TrainingCategory.Name == categoryFilter);

            var filteredTrainings = await query.ToListAsync();
            return _mapper.Map<List<TrainingViewModel>>(filteredTrainings);
        }

        public async Task<List<TrainingRatingViewModel>> GetRatingsBySearchQueryAsync(string searchQuery, string ratingFilter, string categoryFilter)
        {
            var ratings = _trainingRatingRepository.GetTrainingRatingsWithDetails();

            if (!string.IsNullOrEmpty(searchQuery))
                ratings = ratings.Where(r => r.Training.Title.Contains(searchQuery));

            if (!string.IsNullOrEmpty(ratingFilter) && int.TryParse(ratingFilter, out int minRating))
                ratings = ratings.Where(r => r.Rating >= minRating);

            if (!string.IsNullOrEmpty(categoryFilter))
                ratings = ratings.Where(r => r.Training.TrainingCategory.Name == categoryFilter);

            var filteredRatings = await ratings.ToListAsync();
            var vm = new List<TrainingRatingViewModel>();
            foreach(var rating in filteredRatings)
            {
                if (rating.CreatedBy != _currentUserId)
                    continue;
                var temp = _mapper.Map<TrainingRatingViewModel>(rating);
                temp.Training = _mapper.Map<TrainingViewModel>(await _trainingRepository.GetTrainingByIdWithDetailsAsync(rating.TrainingId));
                vm.Add(temp);
            }
            return vm;
        }
        #endregion

        #region Private Methods
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            }
            return currentUserId;
        }
        #endregion
    }
}
