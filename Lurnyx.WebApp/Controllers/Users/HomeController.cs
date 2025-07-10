using AutoMapper;
using Lurnyx.Resources.Constants;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.Interfaces.Users;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Authentication;
using Lurnyx.WebApp.Models;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Lurnyx.WebApp.Controllers
{
    [Authorize(Roles = "SUPER_ADMIN,USER")]
    [Route("User/[controller]/[action]")]
    public class HomeController : ControllerBase<HomeController>
    {
        private readonly ITrainingService _trainingService;
        private readonly IUserService _userService;
        private readonly ITopicService _topicService;
        private readonly ITrainingCategoryService _trainingCategoryService;
        private readonly ITrainingRatingService _trainingRatingService;
        private readonly IUserDashboardService _userDashboardService; 
        private readonly IUserTopicProgressService _userTopicProgressService;
        private readonly IUserTrainingProgressService _userTrainingProgressService;
        private readonly SignInManager _signInManager;

        public HomeController(
                            ITrainingService trainingService,
                            ITopicService topicService,
                            ITrainingCategoryService trainingCategoryService,
                            ITrainingRatingService trainingRatingService,
                            IUserTrainingProgressService userTrainingProgressService,
                            IHttpContextAccessor httpContextAccessor,
                            ILoggerFactory loggerFactory,
                            IConfiguration configuration,
                            IUserService userService,
                            IUserTopicProgressService userTopicProgressService,
                            IUserDashboardService userDashboardService,
                            SignInManager signInManager,
                            IMapper mapper = null)
            : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _trainingService = trainingService ?? throw new ArgumentNullException(nameof(trainingService));
            _topicService = topicService ?? throw new ArgumentNullException(nameof(topicService));
            _trainingCategoryService = trainingCategoryService ?? throw new ArgumentNullException(nameof(trainingCategoryService));
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
            _trainingRatingService = trainingRatingService ?? throw new ArgumentNullException(nameof(trainingRatingService));
            _userTrainingProgressService = userTrainingProgressService ?? throw new ArgumentNullException(nameof(userTrainingProgressService));
            _userTopicProgressService = userTopicProgressService ?? throw new ArgumentNullException(nameof(userTopicProgressService));
            _userDashboardService = userDashboardService ?? throw new ArgumentNullException(nameof(userDashboardService));
            _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager)); 
        }

        public async Task<IActionResult> Dashboard()
        {
            try
            {
                // 1. Fetch dynamic data from the service
                var dashboardData = await _userDashboardService.GetDashboardDataAsync();

                // 2. Map the service DTO to the ViewModel the view expects
                var model = _mapper.Map<DashboardDto>(dashboardData);

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching dashboard data for current user.");
                TempData["ToastError"] = "Could not load your dashboard. Please try again later.";
                
                // Initialize the model with empty, non-null properties to prevent view errors
                var emptyModel = new DashboardDto
                {
                    Stats = new(),
                    RecentActivities = new(),
                    Progress = new(),
                    SuggestedTrainings = new()
                };
                return View(emptyModel);
            }
        }

        public async Task<IActionResult> BrowseTrainings(string searchQuery = "", string ratingFilter = "", string categoryFilter = "", int page = 1)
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
                return RedirectToAction(nameof(Dashboard));
            }
        }

        public async Task<IActionResult> Training(int id)
        {
            try
            {
                var training = await _trainingService.GetTrainingByIdAsync(id);
                ViewBag.HasUserStartedTraining = await _userTrainingProgressService.HasUserStartedTrainingAsync(id);
                if(!ViewBag.HasUserStartedTraining)
                {
                    await _userTrainingProgressService.RecordTrainingProgressAsync(id, Enums.TrainingProgressStatusValue.VIEWED);
                }
                return View(training);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading training details.");
                TempData["ToastError"] = "An unexpected error occurred while loading the training details.";
                return RedirectToAction("BrowseTrainings");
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
                TempData["ToastError"] = "An unexpected error occurred while starting the training.";
                return RedirectToAction("Training", new { id });
            }
        }

        public async Task<IActionResult> TrainingMaterials(int id)
        {

            try
            {
                if(!await _userTopicProgressService.HasUserStartedTopicAsync(id))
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
                return RedirectToAction("BrowseTrainings");
            }
        }

        public async Task<IActionResult> Ratings(string searchQuery = "", string ratingFilter = "", string categoryFilter = "", int page = 1)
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
                return RedirectToAction(nameof(Dashboard));
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditRatings(int id)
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
                return RedirectToAction("Ratings");
            }  
        }

        [HttpPost]
        public async Task<IActionResult> EditRatings(TrainingRatingDto model)
        {
            try
            {
                await _trainingRatingService.UpdateTrainingRatingAsync(model);
                return RedirectToAction("Ratings");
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
                    return RedirectToAction(nameof(BrowseTrainings));
                }

                await _trainingRatingService.SubmitRatingAsync(trainingId, ratingValue, comment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting the rating for Training ID {TrainingId}", trainingId);
                TempData["ToastError"] = "An unexpected error occurred while submitting the rating.";
            }
            
            return RedirectToAction("Training", new { id = trainingId });
        }
    }
}