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
    /// <summary>
    /// Service for managing Training Ratings, aligned with the generic repository pattern.
    /// </summary>
    public class TrainingRatingService : ITrainingRatingService
    {
        #region Fields and Constructor
        private readonly ITrainingRepository _trainingRepository;
        private readonly ITrainingRatingRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly int _currentUserId;

        public TrainingRatingService(
            ITrainingRepository trainingRepository,
            ITrainingRatingRepository repository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            _trainingRepository = trainingRepository;
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _currentUserId = GetCurrentUserId(_httpContextAccessor);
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
        
        private async Task<List<TrainingRatingViewModel>> GetTrainingRatingsByCurrentUser()
        {
            var allTrainingRatings = await _repository.GetAllWithDetailsAsync();
            var trainingRatings = allTrainingRatings.Where(tr => tr.CreatedBy == _currentUserId).ToList();
                

            return await MapTrainingRatingsToViewModels(trainingRatings);
        }

        private async Task<List<TrainingRatingViewModel>> MapTrainingRatingsToViewModels(List<TrainingRating> trainingRatings)
        {
            var viewModels = _mapper.Map<List<TrainingRatingViewModel>>(trainingRatings);


            foreach (var vm in viewModels)
            {
                vm.Training = _mapper.Map<TrainingViewModel>(await _trainingRepository.GetByIdWithDetailsAsync(vm.TrainingId));
            }

            return viewModels;
        }
        #endregion

        #region Create
       
        public async Task SubmitRatingAsync(int trainingId, int rating, string comment)
        {
            EnsureUserIsAuthenticated();
            try
            {
                var ratings = await GetTrainingRatingsByCurrentUser();
                var rate = ratings.Where(tr => tr.TrainingId == trainingId).FirstOrDefault();
   
                rate.Rating = rating;
                rate.Comments = comment;
                await UpdateTrainingRatingAsync(rate);
                return;
            }
            catch (NullReferenceException)
            {
                var newRating = new TrainingRating();
                newRating.TrainingId = trainingId;
                newRating.Rating = rating;
                newRating.Comments = comment;
                var now = DateTime.UtcNow;
                newRating.UpdatedAt = now;
                newRating.CreatedAt = now;
                newRating.CreatedBy = _currentUserId;
                newRating.UpdatedBy = _currentUserId;

                await _repository.AddAsync(newRating, _currentUserId);
                await _unitOfWork.SaveChangesAsync();
            }
        }
        #endregion

        #region Read
        public async Task<PaginatedList<TrainingRatingViewModel>> GetPaginatedAndFilteredWithDetailsAsync(
            int pageNumber, int pageSize, string searchQuery, string ratingFilter, string categoryFilter)
        {
            var paginatedRatings = await _repository.GetPaginatedAndFilteredWithDetailsAsync(
                pageNumber, pageSize, searchQuery, ratingFilter, categoryFilter, _currentUserId);

            var trainingRatingViewModels = _mapper.Map<List<TrainingRatingViewModel>>(paginatedRatings.Items);

            foreach (var vm in trainingRatingViewModels)
            {
                vm.Training = _mapper.Map<TrainingViewModel>(await _trainingRepository.GetByIdWithDetailsAsync(vm.TrainingId));
            }

            return new PaginatedList<TrainingRatingViewModel>(
                trainingRatingViewModels,
                paginatedRatings.TotalCount,
                paginatedRatings.PageNumber,
                pageSize);
        }

        public async Task<List<TrainingRatingViewModel>> GetAllTrainingRatingsAsync()
        {
            var trainingRatings = await _repository.GetAllWithDetailsAsync();

            return await MapTrainingRatingsToViewModels(trainingRatings);
        }

        public async Task<TrainingRatingViewModel> GetTrainingRatingByIdAsync(int id)
        {
            var trainingRating = await _repository.GetByIdWithDetailsAsync(id);
            
            var viewModel = _mapper.Map<TrainingRatingViewModel>(trainingRating);
            viewModel.Training = _mapper.Map<TrainingViewModel>(await _trainingRepository.GetByIdWithDetailsAsync(trainingRating.TrainingId));

            return viewModel;
        }
        #endregion

        #region Update
        public async Task UpdateTrainingRatingAsync(TrainingRatingViewModel model)
        {
            EnsureUserIsAuthenticated();

            var trainingRating = await _repository.GetByIdWithDetailsAsync(model.Id);
            
            trainingRating.Rating = model.Rating;
            trainingRating.Comments = string.IsNullOrEmpty(model.Comments) ? trainingRating.Comments : model.Comments;
            trainingRating.UpdatedBy = _currentUserId;
            trainingRating.UpdatedAt = DateTime.UtcNow;

            _repository.Update(trainingRating, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Delete
        public async Task DeleteTrainingRatingAsync(int id)
        {
            EnsureUserIsAuthenticated();
            
            await _repository.DeleteAsync(id, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion
    }
}