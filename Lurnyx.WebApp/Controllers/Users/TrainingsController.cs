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
        public async Task<IActionResult> Index(string searchQuery = "", string ratingFilter = "", string categoryFilter = "", int page = 1)
        {
            try
            {
                // 1. Fetch all categories to populate the filter dropdown and to find the ID of the selected category.
                var createViewModel = await _trainingService.GetCreateViewModelAsync();
                var allCategories = createViewModel.CategoryList;

                // 2. Determine the integer ID for the selected category name (string).
                // The repository expects an ID, but the form submits a name.
                int? categoryId = null;
                if (!string.IsNullOrEmpty(categoryFilter))
                {
                    var selectedCategory = allCategories.FirstOrDefault(c => c.Name.Equals(categoryFilter, StringComparison.OrdinalIgnoreCase));
                    if (selectedCategory != null)
                    {
                        categoryId = selectedCategory.Id;
                    }
                }

                // 3. Parse the rating filter value.
                int.TryParse(ratingFilter, out var rating);
                var ratingValue = string.IsNullOrEmpty(ratingFilter) ? (int?)null : rating;

                // 4. Fetch the paginated list of trainings from the service using the resolved filters.
                var paginatedTrainings = await _trainingService.GetPaginatedTrainingsAsync(page, Const.CardsPageSize, searchQuery, categoryId, ratingValue);

                // 5. Construct the final view model that the view expects (@model PaginationTrainingsViewModel).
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
                TempData["ToastError"] = "An unexpected error occurred while fetching trainings.";
                return RedirectToAction("Index", "Dashboard");
            }
        }

        public async Task<IActionResult> Training(int id)
        {
            try
            {
                var training = await _trainingService.GetTrainingByIdAsync(id);
                ViewBag.HasUserStartedTraining = await _userTrainingProgressService.HasUserStartedTrainingAsync(id);
                if (!ViewBag.HasUserStartedTraining)
                {
                    await _userTrainingProgressService.RecordTrainingProgressAsync(id, Enums.TrainingProgressStatusValue.VIEWED);
                }
                return View(training);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading training details.");
                TempData["ToastError"] = "An unexpected error occurred while loading the training details.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> StartTraining(int id)
        {
            try
            {
                if (!await _userTrainingProgressService.HasUserStartedTrainingAsync(id))
                {
                    await _userTrainingProgressService.RecordTrainingProgressAsync(id, Enums.TrainingProgressStatusValue.STARTED);
                    await _userTopicProgressService.ViewTopicsAsync(id);
                }
                return RedirectToAction("Training", new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting training with ID {TrainingId}", id);
                TempData["ToastError"] = "Error starting a training.";
                return RedirectToAction("Training", new { id });
            }
        }

        public async Task<IActionResult> TrainingMaterials(int id, int trainingId)
        {

            try
            {
                if (!await _userTrainingProgressService.HasUserStartedTrainingAsync(trainingId))
                {
                    await _userTrainingProgressService.RecordTrainingProgressAsync(trainingId, Enums.TrainingProgressStatusValue.STARTED);
                }
                if (!await _userTopicProgressService.HasUserStartedTopicAsync(id))
                {
                    await _userTopicProgressService.RecordTopicProgressAsync(id, Enums.TopicProgressStatusValue.STARTED);
                }
                var topic = await _topicService.GetTopicByIdAsync(id);
                return View(topic);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading training materials.");
                TempData["ToastError"] = "An unexpected error occurred while loading the training materials.";
                return RedirectToAction(nameof(Index));
            }
        }

    }
}
