using AutoMapper;
using Lurnyx.Data.Models;
using Lurnyx.Resources.Constants;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Authentication;
using Lurnyx.WebApp.Models.UserViewModel;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Lurnyx.WebApp.Controllers
{
    [Authorize(Roles = "SUPER_ADMIN,USER")]
    public class HomeController : ControllerBase<HomeController>
    {
        private readonly ITrainingService _trainingService;
        private readonly IUserService _userService;
        private readonly ITopicService _topicService;
        private readonly ITrainingCategoryService _trainingCategoryService;
        private readonly ITrainingRatingService _trainingRatingService;
        private readonly SignInManager _signInManager;

        public HomeController(
                            ITrainingService trainingService,
                            ITopicService topicService,
                            ITrainingCategoryService trainingCategoryService,
                            ITrainingRatingService trainingRatingService,
                            IHttpContextAccessor httpContextAccessor,
                            ILoggerFactory loggerFactory,
                            IConfiguration configuration,
                            IUserService userService,
                            SignInManager signInManager,
                            IMapper mapper = null)
            : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _trainingService = trainingService ?? throw new ArgumentNullException(nameof(trainingService));
            _topicService = topicService ?? throw new ArgumentNullException(nameof(topicService));
            _trainingCategoryService = trainingCategoryService ?? throw new ArgumentNullException(nameof(trainingCategoryService));
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
            _trainingRatingService = trainingRatingService ?? throw new ArgumentNullException(nameof(trainingRatingService));
            _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager)); 
        }

        // Public landing page (future use)
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        // Dashboard page with mock data. No database connection yet.
        public IActionResult Dashboard()
        {

            var model = new DashboardViewModel
            {
                Stats = new DashboardStats
                {
                    TotalTrainingsDownloaded = 247,
                    TotalTrainingsDownloadedChange = "+123.1 this month",
                    TrainingsRated = 89,
                    TrainingsRatedChange = "+85.1 this month",
                    MostViewedTraining = "Advance React Development",
                    MostViewedTrainingViews = "1,247 views"
                },
                RecentActivities = new List<RecentActivity>
                {
                    new RecentActivity
                    {
                        Action = "Downloaded",
                        Training = "\"Advanced JavaScript\"",
                        TimeAgo = "2 hours ago",
                        Icon = "downloadwhite.svg"
                    },
                    new RecentActivity
                    {
                        Action = "Rated",
                        Training = "\"Python Basics\" - 5 stars",
                        TimeAgo = "1 day ago",
                        Icon = "starwhite.svg"
                    },
                    new RecentActivity
                    {
                        Action = "Started",
                        Training = "\"Machine Learning Intro\"",
                        TimeAgo = "3 days ago",
                        Icon = "play.svg"
                    },
                    new RecentActivity
                    {
                        Action = "Completed",
                        Training = "\"CSS Grid Layout\"",
                        TimeAgo = "1 week ago",
                        Icon = "completecookie.svg"
                    }
                },
                Progress = new LearningProgress
                {
                    CompletionRate = 87,
                    StudyStreak = 12,
                    AverageRating = 4.6
                },
                SuggestedTrainings = new List<SuggestedTraining>
                {
                    new SuggestedTraining
                    {
                        Title = "Advanced React Patterns",
                        Description = "Master advanced React concepts and design patterns for scalable applications including context API, hooks, and performance optimization techniques.",
                        ImageUrl = "react-training.svg",
                        Rating = 4.8,
                        ReviewCount = 324
                    },
                    new SuggestedTraining
                    {
                        Title = "Data Science with Python",
                        Description = "Complete guide to data analysis, visualization, and machine learning with Python including pandas, numpy, scikit-learn, matplotlib, seaborn, and TensorFlow for deep learning applications.",
                        ImageUrl = "python-training.svg",
                        Rating = 4.9,
                        ReviewCount = 189
                    },
                    new SuggestedTraining
                    {
                        Title = "Flutter Mobile Development",
                        Description = "Build beautiful cross-platform mobile apps with Flutter and Dart including state management, animations, and platform-specific integrations.",
                        ImageUrl = "flutter-training.svg",
                        Rating = 4.7,
                        ReviewCount = 156
                    },
                    new SuggestedTraining
                    {
                        Title = "AWS Cloud Fundamentals",
                        Description = "Learn cloud computing essentials with Amazon Web Services from scratch including EC2, S3, Lambda, RDS, VPC, IAM, and CloudFormation services with hands-on labs.",
                        ImageUrl = "aws-training.svg",
                        Rating = 4.6,
                        ReviewCount = 203
                    }
                }
            };
            return View(model);
        }

        public async Task<IActionResult> BrowseTrainings(string searchQuery = "", string ratingFilter = "", string categoryFilter = "", int page = 1)
        {
            try
            {
                int.TryParse(ratingFilter, out var rating);
                int.TryParse(categoryFilter, out var category);
                var ratingValue = string.IsNullOrEmpty(ratingFilter) ? (int?)null : rating;
                var categoryValue = string.IsNullOrEmpty(categoryFilter) ? (int?)null : category;

                var model = await _trainingService.GetPaginatedTrainingsAsync(page, Const.CardsPageSize, searchQuery, categoryValue, ratingValue);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching trainings for Browse.");
                TempData["ToastError"] = "An unexpected error occurred while fetching trainings.";
                return RedirectToAction(nameof(Dashboard));
            }
        }

        public async Task<IActionResult> Training(int id)
        {

            try
            {
                var training = await _trainingService.GetTrainingByIdAsync(id);
                return View(training);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading training details.");
                TempData["ToastError"] = "An unexpected error occurred while loading the training details.";
                return RedirectToAction("BrowseTrainings");
            }
        }

        public async Task<IActionResult> TrainingMaterials(int id)
        {

            try
            {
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
                // FIX: Replaced non-existent _homeService with the correct _trainingRatingService
                var model = await _trainingRatingService.GetPaginatedAndFilteredWithDetailsAsync(page, Const.HorziontalCardPageSize, searchQuery, ratingFilter, categoryFilter);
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
        public async Task<IActionResult> EditRatings(TrainingRatingViewModel model)
        {
            try
            {
                await _trainingRatingService.UpdateTrainingRatingAsync(model);
                TempData["ToastSuccess"] = "Rating updated succesfully.";
                return RedirectToAction("Ratings");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating rating of {model.Training.Title}!");
                TempData["ToastError"] = "An unexpected error occured while updating rating.";
                return RedirectToAction("EditRatings", new { id = model.Id });
            }
        }


        [HttpPost]
        public async Task<IActionResult> SubmitRatingAsync(int trainingId = 0, int ratingValue = 0, string comment = "")
        {
            try
            {
                await _trainingRatingService.SubmitRatingAsync(trainingId, ratingValue, comment);
                TempData["ToastSucess"] = "Rating submitted succesfully.";
                return RedirectToAction("Training", new { id = trainingId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting the rating");
                TempData["ToastError"] = "An unexpected error occurred while submitting the rating.";
                return RedirectToAction("Training");
            }
        }

        public async Task<IActionResult> UserProfile()
        {
            try
            {
                var user = await _userService.GetCurrentUserDetailsAsync();
                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user profile.");
                TempData["ToastError"] = "An unexpected error occurred while loading the user profile.";
                return RedirectToAction(nameof(Dashboard));
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditProfileInfo()
        {
            try
            {
                var user = await _userService.GetCurrentUserDetailsAsync();
                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user profile.");
                TempData["ToastError"] = "An unexpected error occurred while updating the profile.";
                return RedirectToAction(nameof(UserProfile));
            }
        }


        [HttpPost]
        public async Task<IActionResult> EditProfileInfo(UserViewModel userViewModel)
        {
            try
            {
                User updatedUser = await _userService.UpdateCurrentUserProfileAsync(userViewModel);
                await _signInManager.RefreshSignInAsync(updatedUser);
                TempData["ToastSuccess"] = "Profile updated successfully.";
                return RedirectToAction(nameof(UserProfile));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user profile.");
                TempData["ToastError"] = "An unexpected error occurred while updating the profile.";
                return RedirectToAction(nameof(UserProfile));
            }
        }

        [HttpGet]
        public async Task<IActionResult> ChangePhoto()
        {
            try
            {
                var user = await _userService.GetCurrentUserDetailsAsync();
                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading change photo page.");
                TempData["ToastError"] = "An unexpected error occurred while loading the change photo page.";
                return RedirectToAction(nameof(UserProfile));
            }
        }

        [HttpPost]
        public async Task<IActionResult> ChangePhoto(UserViewModel model)
        {
            try
            {
                User updatedUser = await _userService.UpdateCurrentUserProfileAsync(model);
                await _signInManager.RefreshSignInAsync(updatedUser);
                TempData["ToastSuccess"] = "Profile photo updated successfully.";
                return RedirectToAction(nameof(UserProfile));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing profile photo.");
                TempData["ToastError"] = "An unexpected error occurred while changing the profile photo.";
                return RedirectToAction(nameof(ChangePhoto));
            }
        }

        public IActionResult ChangePassword()
        {
            return View();
        }
    }
}