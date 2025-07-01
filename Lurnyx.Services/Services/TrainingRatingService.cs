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
            _currentUserId = GetCurrentUserId();
        }
        #endregion

        #region Create
        public async Task AddTrainingRatingAsync(int trainingId, int rating, string comments)
        {
            var ratings =  await GetTrainingRatingsByCurrentUser();
            var rated = ratings.Any(tr => tr.TrainingId == trainingId);

            if (rated)
            {
                await UpdateTrainingRatingAsync(trainingId, rating, comments);
                return;
            }
            var trainingRating = new TrainingRating
            {
                TrainingId = trainingId,
                Rating = rating,
                Comments = comments,
                CreatedBy = _currentUserId,
                UpdatedBy = _currentUserId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _repository.AddTrainingRatingAsync(trainingRating);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Read
        public async Task<List<TrainingRatingViewModel>> GetAllTrainingRatingsAsync()
        {
            var trainingRatings = await _repository.GetTrainingRatingsWithDetails()
                .ToListAsync();

            return await MapTrainingRatingsToViewModels(trainingRatings);
        }

        public async Task<TrainingRatingViewModel> GetTrainingRatingByIdAsync(int id)
        {
            var trainingRating = await _repository.GetTrainingRatingByIdAsync(id);
            if (trainingRating == null)
            {
                throw new InvalidOperationException(Resources.Messages.Errors.RatingDoesNotExist);
            }

            var viewModel = _mapper.Map<TrainingRatingViewModel>(trainingRating);
            viewModel.Training = _mapper.Map<TrainingViewModel>(await _trainingRepository.GetTrainingByIdWithDetailsAsync(trainingRating.TrainingId));

            return viewModel;
        }

        public async Task<List<TrainingRatingViewModel>> GetTrainingRatingsByTrainingIdAsync(int trainingId)
        {
            var trainingRatings = await _repository.GetTrainingRatingsWithDetails()
                .Where(tr => tr.TrainingId == trainingId)
                .ToListAsync();

            return await MapTrainingRatingsToViewModels(trainingRatings);
        }

        public async Task<List<TrainingRatingViewModel>> GetTrainingRatingsByCurrentUser()
        {
            var trainingRatings = await _repository.GetTrainingRatingsWithDetails()
                .Where(tr => tr.CreatedBy == _currentUserId)
                .ToListAsync();

            return await MapTrainingRatingsToViewModels(trainingRatings);
        }

        #endregion

        #region Update
        public async Task UpdateTrainingRatingAsync(int trainingId, int rating, string comments)
        {
            var ratings = await GetTrainingRatingsByCurrentUser();
            var trainingRating = await _repository.GetTrainingRatingByIdAsync(ratings.FirstOrDefault(tr => tr.TrainingId == trainingId).Id);
            if (trainingRating == null)
            {
                throw new InvalidOperationException(Resources.Messages.Errors.RatingDoesNotExist);
            }

            trainingRating.Rating = rating;
            trainingRating.Comments = string.IsNullOrEmpty(comments) ? trainingRating.Comments : comments;
            trainingRating.UpdatedBy = _currentUserId;
            trainingRating.UpdatedAt = DateTime.UtcNow;

            _repository.UpdateTrainingRating(trainingRating);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Delete
        public async Task DeleteTrainingRatingAsync(int id)
        {
            if (!await _repository.TrainingRatingExists(id))
            {
                throw new InvalidOperationException(Resources.Messages.Errors.RatingDoesNotExist);
            }

            await _repository.DeleteTrainingRatingAsync(id, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Helpers
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            }
            return currentUserId;
        }

        private async Task<List<TrainingRatingViewModel>> MapTrainingRatingsToViewModels(List<TrainingRating> trainingRatings)
        {
            var viewModels = _mapper.Map<List<TrainingRatingViewModel>>(trainingRatings);

           
            foreach(var vm in viewModels)
            {
                vm.Training = _mapper.Map<TrainingViewModel>(await _trainingRepository.GetTrainingByIdWithDetailsAsync(vm.TrainingId));
            }

            return viewModels;
        }
        #endregion
    }
}