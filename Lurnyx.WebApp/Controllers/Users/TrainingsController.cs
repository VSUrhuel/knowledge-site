using AutoMapper;
using Lurnyx.Resources.Constants;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.Interfaces.Users;
using Lurnyx.WebApp.Models;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lurnyx.WebApp.Controllers.Users
{
    [Authorize(Roles = "SUPER_ADMIN,USER")]
    [Route("User/[controller]/[action]")]
    public class TrainingsController : ControllerBase<TrainingsController>
    {
        private readonly ITrainingService _trainingService;
        private readonly IUserService _userService;
        private readonly ITopicService _topicService;
        private readonly ITrainingCategoryService _trainingCategoryService;
        private readonly IUserTopicProgressService _userTopicProgressService;
        private readonly IUserTrainingProgressService _userTrainingProgressService;


        public TrainingsController(
                            IHttpContextAccessor httpContextAccessor,
                            ILoggerFactory loggerFactory,
                            IConfiguration configuration,
                            ITrainingService trainingService,
                            IUserService userService,
                            ITopicService topicService,
                            ITrainingCategoryService trainingCategoryService,
                            IUserTopicProgressService userTopicProgressService,
                            IUserTrainingProgressService userTrainingProgressService,
                            IMapper mapper = null)
            : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _trainingService = trainingService ?? throw new ArgumentNullException(nameof(trainingService));
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
            _topicService = topicService ?? throw new ArgumentNullException(nameof(topicService));
            _trainingCategoryService = trainingCategoryService ?? throw new ArgumentNullException(nameof(trainingCategoryService));
            _userTopicProgressService = userTopicProgressService ?? throw new ArgumentNullException(nameof(userTopicProgressService));
            _userTrainingProgressService = userTrainingProgressService ?? throw new ArgumentNullException(nameof(userTrainingProgressService));
        }
        
        /// <summary>
        /// GET /User/Trainings
        /// Displays a paginated list of trainings, filtered by search query, category, and rating.
        /// </summary>
        /// <param name="searchQuery">The search query to filter trainings by.</param>
        /// <param name="ratingFilter">The rating filter to apply to trainings.</param>
        /// <param name="categoryFilter">The category filter to apply to trainings.</param>
        /// <param name="page">The page number to display.</param>
        /// <returns>The view to list all trainings, filtered by the provided criteria.</returns>
        [HttpGet]
        public async Task<IActionResult> Index(string searchQuery = "", string ratingFilter = "", string categoryFilter = "", int page = 1)
        {
            try
            {
                var createViewModel = await _trainingService.GetCreateViewModelAsync();
                var allCategories = createViewModel.CategoryList;

                int? categoryId = null;
                if (!string.IsNullOrEmpty(categoryFilter))
                {
                    var selectedCategory = allCategories.FirstOrDefault(c => c.Name.Equals(categoryFilter, StringComparison.OrdinalIgnoreCase));
                    if (selectedCategory != null)
                    {
                        categoryId = selectedCategory.Id;
                    }
                }

                int.TryParse(ratingFilter, out var rating);
                var ratingValue = string.IsNullOrEmpty(ratingFilter) ? (int?)null : rating;

                var paginatedTrainings = await _trainingService.GetPaginatedTrainingsAsync(page, Const.CardsPageSize, searchQuery, categoryId, ratingValue);

                var model = new PaginationTrainingsViewModel
                {
                    Trainings = paginatedTrainings,
                    AllCategories = allCategories,
                    CurrentSearchQuery = searchQuery,
                    CurrentRatingFilter = ratingFilter,
                    CurrentCategoryFilter = categoryFilter
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching trainings for Browse action.");
                TempData["ToastError"] = Lurnyx.Resources.Messages.Errors.GenericError;
                return RedirectToAction("Index", "Dashboard");
            }
        }

        /// <summary>
        /// GET /User/Trainings/{id}
        /// </summary>
        /// <param name="id">The ID of the training to display.</param>
        /// <returns>The view with the training details, or a 404 if the training does not exist.</returns>
        /// <exception cref="Exception">Logs an error and displays a generic error message when an unexpected error occurs.</exception>
        [HttpGet]
        public async Task<IActionResult> Training(int id)
        {
            try
            {
                var training = await _trainingService.GetTrainingByIdAsync(id);
                ViewBag.HasUserStartedTraining = await _userTrainingProgressService.CheckTrainingStatusAsync(id, Enums.TrainingProgressStatusValue.STARTED);
                ViewBag.HasUserEnrolledTraining = await _userTrainingProgressService.CheckTrainingStatusAsync(id, Enums.TrainingProgressStatusValue.ENROLLED);
                if (await _userTrainingProgressService.CheckTrainingStatusAsync(id, Enums.TrainingProgressStatusValue.ENROLLED))
                {
                    ViewBag.HasCompletedTraining = await _userTrainingProgressService.CheckTrainingCompletionAsync(id);
                    if(ViewBag.HasCompletedTraining)
                    {
                        await _userTrainingProgressService.MarkTrainingAsCompleteAsync(id);
                    }
                }
                if (!ViewBag.HasUserStartedTraining && !ViewBag.HasUserEnrolledTraining)
                {
                    await _userTrainingProgressService.RecordTrainingProgressAsync(id, Enums.TrainingProgressStatusValue.VIEWED);
                }
                await _trainingService.IncrementViewCountAsync(id);
                return View(training);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading training details.");
                TempData["ToastError"] = Lurnyx.Resources.Messages.Errors.GenericError;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Initiates the training for a user if it has not been started yet.
        /// </summary>
        /// <param name="id">The ID of the training to start.</param>
        /// <returns>A redirect to the training view after updating progress, or an error message if an exception occurs.</returns>
        /// <exception cref="Exception">Logs an error and displays a generic error message when an unexpected error occurs.</exception>
        [HttpGet]
        public async Task<IActionResult> StartTraining(int id)
        {
            try
            {
                if (!await _userTrainingProgressService.CheckTrainingStatusAsync(id, Enums.TrainingProgressStatusValue.STARTED))
                {
                    await _userTrainingProgressService.RecordTrainingProgressAsync(id, Enums.TrainingProgressStatusValue.STARTED);
                }
                return RedirectToAction("Training", new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting training with ID {TrainingId}", id);
                TempData["ToastError"] = Lurnyx.Resources.Messages.Errors.GenericError;
                return RedirectToAction("Training", new { id });
            }
        }

        public async Task<IActionResult> EnrollTraining(int id)
        {
            try
            {
                if (!await _userTrainingProgressService.CheckTrainingStatusAsync(id, Enums.TrainingProgressStatusValue.ENROLLED))
                {
                    await _userTrainingProgressService.RecordTrainingProgressAsync(id, Enums.TrainingProgressStatusValue.ENROLLED);
                }
                return RedirectToAction("Training", new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting training with ID {TrainingId}", id);
                TempData["ToastError"] = Lurnyx.Resources.Messages.Errors.GenericError;
                return RedirectToAction("Training", new { id });
            }
        }


        /// <summary>
        /// GET /User/Trainings/TrainingMaterials/{id}
        /// </summary>
        /// <param name="id">The ID of the topic to display the materials for.</param>
        /// <param name="trainingId">The ID of the training the topic belongs to.</param>
        /// <returns>The view with the topic materials, or a 404 if the topic does not exist.</returns>
        /// <exception cref="Exception">Logs an error and displays a generic error message when an unexpected error occurs.</exception>
        [HttpGet]
        public async Task<IActionResult> TrainingMaterials(int id, int trainingId)
        {

            try
            {
                await _userTopicProgressService.RecordTopicProgressAsync(id, Enums.TopicProgressStatusValue.VIEWED);
                var topic = await _topicService.GetTopicByIdAsync(id);
                return View(topic);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading training materials.");
                TempData["ToastError"] = Lurnyx.Resources.Messages.Errors.GenericError;
                return RedirectToAction(nameof(Index));
            }
        }

    }
}
