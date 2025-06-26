using AutoMapper;
using Lurnyx.WebApp.Models.UserViewModel;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lurnyx.WebApp.Controllers
{
    public class HomeController : ControllerBase<HomeController>
    {
        public HomeController(IHttpContextAccessor httpContextAccessor,
                             ILoggerFactory loggerFactory,
                             IConfiguration configuration,
                             IMapper mapper = null)
            : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
        }

        // Public landing page (future use)
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        // Protected Views (Require Login)
        [Authorize(Roles = "SUPER_ADMIN,USER")]
        // Dashboard page with mock data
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
        public IActionResult BrowseTrainings()
        {
            return View();
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult Training()
        {
            return View();
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult TrainingMaterials()
        {
            return View();
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult Ratings()
        {
            return View();
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult UserProfile()
        {
            return View();
        }
    }
}