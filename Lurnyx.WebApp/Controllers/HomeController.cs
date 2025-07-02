using AutoMapper;
using Lurnyx.Resources.Constants;
using Lurnyx.Services.Interfaces;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Lurnyx.WebApp.Models.UserViewModel;


namespace Lurnyx.WebApp.Controllers
{
    [Authorize(Roles = "SUPER_ADMIN,USER")]
    public class HomeController : ControllerBase<HomeController>
    {
        private readonly IHomeService _homeService;
        private readonly ITrainingService _trainingService;
        private readonly ITopicService _topicService;
        private readonly ITrainingCategoryService _trainingCategoryService;
        public HomeController(
                            IHomeService homeService,
                            ITrainingService trainingService,
                            ITopicService topicService,
                            ITrainingCategoryService trainingCategoryService,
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
            ViewBag.LoginView = true;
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
            ViewBag.LoginView = true;
            try
            {
                var model = await _homeService.GetPaginatedTrainingsAsync(page, Const.CardsPageSize, searchQuery, ratingFilter, categoryFilter);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching trainings for browsing.");
                TempData["ToastError"] = "An unexpected error occurred while fetching trainings.";
                return RedirectToAction(nameof(Dashboard));
            }
        }


        public async Task<IActionResult> Training(int id)
        {
            ViewBag.LoginView = true;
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

        public async Task<IActionResult> TrainingMaterials(int id)
        {
            ViewBag.LoginView = true;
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

        public IActionResult Ratings()
        {
            
            return View();
        }

        public IActionResult EditRatings()
        {
            ViewBag.LoginView = true;
            return View();
        }

        public IActionResult UserProfile()
        {
            ViewBag.LoginView = true;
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

        public IActionResult EditProfileInfo()
        {
            ViewBag.LoginView = true;
            var model = new UserProfileViewModel
            {
                FullName = $"{User.Identity.Name}",
                Email = "example@lurnyx.com",
                ContactNumber = "+63 912 345 6789",
                OrganizationName = "Alliance Software Inc.",
            };

            return View(model);
        }

        public IActionResult ChangePhoto()
        {
            ViewBag.LoginView = true;
            var model = new UserProfileViewModel
            {
                ProfileImageUrl = "/img/default-profile.jpg"
            };

            return View(model);
        }
    }
}