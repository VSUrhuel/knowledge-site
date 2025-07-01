using AutoMapper;
using Lurnyx.Resources.Constants;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Models;
using Lurnyx.WebApp.Models.UserViewModel;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace Lurnyx.WebApp.Controllers
{
    public class HomeController : ControllerBase<HomeController>
    {
        private readonly IHomeService _homeService;
        private readonly ITrainingService _trainingService;
        private readonly ITopicService _topicService;
        private readonly ITrainingCategoryService _trainingCategoryService;
        private readonly ITrainingRatingService _trainingRatingService;
        public HomeController(
                            IHomeService homeService,
                            ITrainingService trainingService,
                            ITopicService topicService,
                            ITrainingCategoryService trainingCategoryService,
                            ITrainingRatingService trainingRatingService,
                            IHttpContextAccessor httpContextAccessor,
                            ILoggerFactory loggerFactory,
                            IConfiguration configuration,
                            IMapper mapper = null)
            : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _homeService = homeService ?? throw new ArgumentNullException(nameof(homeService));
            _trainingService = trainingService ?? throw new ArgumentNullException(nameof(trainingService));
            _topicService = topicService ?? throw new ArgumentNullException(nameof(topicService));
            _trainingCategoryService = trainingCategoryService ?? throw new ArgumentNullException(nameof(trainingCategoryService));
            _trainingRatingService = trainingRatingService ?? throw new ArgumentNullException(nameof(trainingRatingService));
        }

        // Public landing page (future use)
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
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

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public async Task<IActionResult> BrowseTrainings(string searchQuery = "", string ratingFilter = "", string categoryFilter = "", int page = 1)
        {
            try
            {
                var filteredTrainings = await _homeService.GetTrainingBySearchQueryAsync(searchQuery, ratingFilter, categoryFilter);
                // Pagination
                const int pageSize = Const.CardsPageSize;
                var totalCount = filteredTrainings.Count;
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var paginatedTrainings = filteredTrainings
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var model = new PaginationTrainingsViewModel
                {
                    Trainings = paginatedTrainings,
                    CurrentPage = page,
                    TotalPages = totalPages,
                    SearchQuery = searchQuery,
                    RatingFilter = ratingFilter,
                    CategoryFilter = categoryFilter,
                    TrainingCategories = _trainingCategoryService.GetAllTrainingCategories().Select(c => c.Name).ToList()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching trainings");
                TempData["ToastError"] ="An unexpected error occurred while feteching trainings.";
                return RedirectToAction("Dashboard");
            }
        }


        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public async Task<IActionResult> Training(int id)
        {
            try
            {
                var training = await _trainingService.GetTrainingByIdAsync(id);
                return View(training);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading training details for ID {TrainingId}", id);
                TempData["ToastError"] = "An unexpected error occurred while loading the training details.";
                return RedirectToAction("BrowseTrainings");
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public async Task<IActionResult> TrainingMaterials(int id)
        {
            try
            {
                var topic = await _topicService.GetTopicByIdAsync(id);
                return View(topic);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading training materials for ID {TrainingId}", id);
                TempData["ToastError"] = "An unexpected error occurred while loading the training materials.";
                return RedirectToAction("BrowseTrainings");
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public async Task<IActionResult> Ratings(string searchQuery = "", string ratingFilter = "", string categoryFilter = "", int page = 1)
        {
            try
            {
                var ratings = await _homeService.GetRatingsBySearchQueryAsync(searchQuery, ratingFilter, categoryFilter);
                // Pagination
                const int pageSize = Const.CardsPageSize;
                var totalCount = ratings.Count;
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var paginatedRatings = ratings
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var model = new PaginationTrainingRatingViewModel
                {
                    TrainingRatings = paginatedRatings,
                    CurrentPage = page,
                    TotalPages = totalPages,
                    SearchQuery = searchQuery,
                    RatingFilter = ratingFilter,
                    CategoryFilter = categoryFilter,
                    TrainingCategories = _trainingCategoryService.GetAllTrainingCategories().Select(c => c.Name).ToList()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading ratings!");
                TempData["ToastError"] = "An unexpected error occurred while loading the ratings.";
                return RedirectToAction("Dashboard");
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        [HttpGet]
        public async Task<IActionResult> EditRatings(int id)
        {
            try
            {
                var rating = await _trainingRatingService.GetTrainingRatingByIdAsync(id);
                if (rating == null)
                {
                    TempData["ToastError"] = "Rating not found.";
                    return RedirectToAction("Ratings");
                }
                return View(rating);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading rating for ID {RatingId}", id);
                TempData["ToastError"] = "An unexpected error occurred while loading the rating.";
                return RedirectToAction("Ratings");
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        [HttpPost]
        public async Task<IActionResult> EditRatings(TrainingRatingViewModel model)
        {
            try
            {
                await _trainingRatingService.UpdateTrainingRatingAsync(model.TrainingId, model.Rating, model.Comments);
                TempData["ToastSuccess"] = "Rating updated successfully.";
                return RedirectToAction("Ratings");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating rating for ID {RatingId}", model.Id);
                TempData["ToastError"] = "An unexpected error occurred while updating the rating.";
                return View(model);
            }
        }

        [Authorize(Roles = "SUPER_ADMIN, USER")]
        [HttpPost]
        public async Task<IActionResult> SubmitRating(int trainingId, int rating, string comments)
        {
            try
            {   
                await _trainingRatingService.AddTrainingRatingAsync(trainingId, rating, comments);
                TempData["ToastSuccess"] = "Rating submitted successfully.";
                return RedirectToAction("Training", new { id = trainingId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting rating for training ID {TrainingId}", trainingId);
                TempData["ToastError"] = "An unexpected error occurred while submitting the rating.";
                return RedirectToAction("Training", new { id = trainingId });
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult UserProfile()
        {
            //Mock data
            var profileImage = "/img/default-profile.jpg"; 

            var userProfileImageUrl = ""; 

            if (!string.IsNullOrWhiteSpace(userProfileImageUrl))
            {
                profileImage = userProfileImageUrl;
            }

            var model = new UserProfileViewModel
            {
                FullName = $"{User.Identity.Name}",
                Email = "example@lurnyx.com",
                ContactNumber = "+63 912 345 6789",
                OrganizationName = "Alliance Software Inc.",
                ProfileImageUrl = profileImage,
                TrainingsRated = 24,
                TrainingsViewed = 156,
                AverageRatingGiven = 4.2,
                YearsAsMember = 2
            };

            return View(model);
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult EditProfileInfo()
        {
            var model = new UserProfileViewModel
            {
                FullName = $"{User.Identity.Name}",
                Email = "example@lurnyx.com",
                ContactNumber = "+63 912 345 6789",
                OrganizationName = "Alliance Software Inc.",
            };

            return View(model);
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult ChangePhoto()
        {
            var model = new UserProfileViewModel
            {
                ProfileImageUrl = "/img/default-profile.jpg"
            };

            return View(model);
        }
    }
}