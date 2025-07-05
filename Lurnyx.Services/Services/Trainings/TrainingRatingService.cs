using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Lurnyx.Services.Services
{
    /// <summary>
    /// Service for managing Training Ratings, aligned with the generic repository pattern.
    /// </summary>
    public class TrainingRatingService : ITrainingRatingService
    {
        #region Fields and Constructor
        private readonly ITrainingRatingRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly int _currentUserId;

        public TrainingRatingService(
            ITrainingRatingRepository repository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _currentUserId = GetCurrentUserId(httpContextAccessor);
        }
        #endregion

        #region Helpers
        private void EnsureUserIsAuthenticated()
        {
            if (_currentUserId == 0)
            {
                throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            }
        }

        private static int GetCurrentUserId(IHttpContextAccessor httpContextAccessor)
        {
            var userIdClaim = httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                return 0; 
            }
            return currentUserId;
        }
        #endregion

        #region Create / Update
       
        /// <summary>
        /// Creates a new training rating or updates an existing one for the current user.
        /// </summary>
        public async Task SubmitRatingAsync(int trainingId, int rating, string comment)
        {
            EnsureUserIsAuthenticated();
            
            // Use the new, efficient repository method
            var existingRating = await _repository.FindByUserAndTrainingAsync(_currentUserId, trainingId);

            if (existingRating != null)
            {
                // Rating exists, so update it.
                existingRating.Rating = rating;
                existingRating.Comments = comment;
                
                _repository.Update(existingRating, _currentUserId);
            }
            else 
            {
                // Rating is new, so create it.
                // Let the repository handle all audit properties (CreatedAt, CreatedBy, etc.)
                var newRating = new TrainingRating
                {
                    TrainingId = trainingId,
                    Rating = rating,
                    Comments = comment
                };

                await _repository.AddAsync(newRating, _currentUserId);
            }
            
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Read
        public async Task<PaginatedList<TrainingRatingViewModel>> GetPaginatedAndFilteredWithDetailsAsync(
            int pageNumber, int pageSize, string searchQuery, string ratingFilter, string categoryFilter)
        {
            var paginatedRatings = await _repository.GetPaginatedAndFilteredWithDetailsAsync(
                pageNumber, pageSize, searchQuery, ratingFilter, categoryFilter, _currentUserId); 

            var trainingRatingViewModels = _mapper.Map<List<TrainingRatingViewModel>>(paginatedRatings.Items);
           
            return new PaginatedList<TrainingRatingViewModel>(
                trainingRatingViewModels,
                paginatedRatings.TotalCount,
                paginatedRatings.PageNumber,
                pageSize);
        }

        public async Task<TrainingRatingViewModel> GetTrainingRatingByIdAsync(int id)
        {
            var trainingRating = await _repository.GetByIdWithDetailsAsync(id);
            
            return _mapper.Map<TrainingRatingViewModel>(trainingRating);
        }
        
        public async Task<TrainingRatingSummaryViewModel> GetRatingSummaryForTrainingAsync(int trainingId)
        {
            var summary = new TrainingRatingSummaryViewModel();
            
            var ratings = await _repository.GetAllByTrainingIdAsync(trainingId);

            if (ratings != null && ratings.Any())
            {
                summary.AverageRating = ratings.Average(r => r.Rating);
                summary.RatingCount = ratings.Count;

                var userRatingEntity = ratings.FirstOrDefault(r => r.CreatedBy == _currentUserId);
                if (userRatingEntity != null)
                {
                    summary.UserRating = _mapper.Map<TrainingRatingViewModel>(userRatingEntity);
                    summary.UserRating.HasExistingRating = true;
                }
            }

            // If UserRating is still null, it means no rating exists for the current user.
            summary.UserRating ??= new TrainingRatingViewModel { HasExistingRating = false, TrainingId = trainingId };

            return summary;
        }
        #endregion

        #region Update
        public async Task UpdateTrainingRatingAsync(TrainingRatingViewModel model)
        {
            EnsureUserIsAuthenticated();

            var trainingRating = await _repository.GetByIdAsync(model.Id);

            if (trainingRating == null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.RatingDoesNotExist);
            }

            if (trainingRating.CreatedBy != _currentUserId)
            {
                throw new UnauthorizedAccessException("You can only update your own ratings.");
            }

            trainingRating.Rating = model.Rating;
            trainingRating.Comments = model.Comments;

            _repository.Update(trainingRating, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Delete
        public async Task DeleteTrainingRatingAsync(int id)
        {
            EnsureUserIsAuthenticated();
            
            var ratingToDelete = await _repository.GetByIdAsync(id);

            // Security check: ensure users can only delete their own ratings.
            if (ratingToDelete.CreatedBy != _currentUserId)
            {
                throw new UnauthorizedAccessException("You can only delete your own ratings.");
            }
            
            await _repository.DeleteAsync(id, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion
    }
}