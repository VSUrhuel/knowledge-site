using AutoMapper;
using Lurnyx.Resources.Constants;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.Interfaces.Users;
using Lurnyx.Services.ServiceModels;
using Lurnyx.Services.Services;
using Lurnyx.Services.Services.Users;
using Lurnyx.WebApp.Models;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lurnyx.WebApp.Controllers.Users
{
    [Authorize(Roles = "SUPER_ADMIN,USER")]
    [Route("User/[controller]/[action]")]
    public class TrainingRatingsController : ControllerBase<TrainingRatingsController>
    {
        private readonly ITrainingService _trainingService;
        private readonly ITrainingRatingService _trainingRatingService;

        public TrainingRatingsController(
                            ITrainingService trainingService,
                            ITrainingRatingService trainingRatingService,
                            IHttpContextAccessor httpContextAccessor,
                            ILoggerFactory loggerFactory,
                            IConfiguration configuration,
                            IMapper mapper = null)
            : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _trainingService = trainingService ?? throw new ArgumentNullException(nameof(trainingService));
            _trainingRatingService = trainingRatingService ?? throw new ArgumentNullException(nameof(trainingRatingService));
        }

        public async Task<IActionResult> Index(string searchQuery = "", string ratingFilter = "", string categoryFilter = "", int page = 1)
        {
            try
            {
                // 1. Fetch the paginated list of ratings for the current user.
                var paginatedRatings = await _trainingRatingService.GetPaginatedAndFilteredWithDetailsAsync(page, Const.HorizontalCardPageSize, searchQuery, ratingFilter, categoryFilter);

                // 2. Fetch all categories to populate the filter dropdown.
                var createViewModel = await _trainingService.GetCreateViewModelAsync();
                var allCategories = createViewModel.CategoryList;

                // 3. Construct the final view model that the Ratings view expects.
                var model = new PaginationTrainingRatingsViewModel
                {
                    TrainingRatings = paginatedRatings,
                    AllCategories = allCategories,
                    CurrentSearchQuery = searchQuery,
                    CurrentRatingFilter = ratingFilter,
                    CurrentCategoryFilter = categoryFilter
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching ratings.");
                TempData["ToastError"] = "An unexpected error occurred while fetching ratings.";
                return RedirectToAction("Index", "Dashboard");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var rating = await _trainingRatingService.GetTrainingRatingByIdAsync(id);
                return View(rating);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading rating for ID {RatingId}", id);
                TempData["ToastError"] = "An unexpected error occurred while loading the rating.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TrainingRatingDto model)
        {
            try
            {
                await _trainingRatingService.UpdateTrainingRatingAsync(model);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating rating of {model.Training.Title}!");
                TempData["ToastError"] = "An unexpected error occurred while updating rating.";
                return RedirectToAction("EditRatings", new { id = model.Id });
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitRating(int trainingId, int ratingValue, string comment)
        {
            try
            {
                if (trainingId <= 0)
                {
                    TempData["ToastError"] = "Could not submit rating for an invalid training.";
                    return RedirectToAction("Index", "Trainings");
                }

                await _trainingRatingService.SubmitRatingAsync(trainingId, ratingValue, comment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting the rating for Training ID {TrainingId}", trainingId);
                TempData["ToastError"] = "An unexpected error occurred while submitting the rating.";
            }

            return RedirectToAction("Index", "Trainings", new { id = trainingId });
        }

    }
}
