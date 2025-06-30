using AutoMapper;
using Lurnyx.WebApp.Models.ViewModels;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Lurnyx.WebApp.Models.UserViewModel;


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
        // Browse Trainings page with mock data
        public IActionResult BrowseTrainings(string searchQuery = "", string ratingFilter = "", string categoryFilter = "", int page = 1)
        {
            // Generate mock data
            var allTrainings = GenerateMockTrainings();

            // Apply filters
            var filteredTrainings = allTrainings
                .Where(t => string.IsNullOrEmpty(searchQuery) ||
                            t.Title.Contains(searchQuery, StringComparison.OrdinalIgnoreCase) ||
                            t.Instructor.Contains(searchQuery, StringComparison.OrdinalIgnoreCase) ||
                            t.Description.Contains(searchQuery, StringComparison.OrdinalIgnoreCase))
                .Where(t => string.IsNullOrEmpty(ratingFilter) ||
                            (ratingFilter == "5" && t.Rating >= 5) ||
                            (ratingFilter == "4" && t.Rating >= 4) ||
                            (ratingFilter == "3" && t.Rating >= 3))
                .Where(t => string.IsNullOrEmpty(categoryFilter) ||
                            t.Category.Equals(categoryFilter, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Pagination
            const int pageSize = 6;
            var totalCount = filteredTrainings.Count;
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var paginatedTrainings = filteredTrainings
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new BrowseTrainingsViewModel
            {
                Trainings = paginatedTrainings,
                CurrentPage = page,
                TotalPages = totalPages,
                SearchQuery = searchQuery,
                RatingFilter = ratingFilter,
                CategoryFilter = categoryFilter
            };

            return View(model);
        }

        private List<TrainingCard> GenerateMockTrainings()
        {
            return new List<TrainingCard>
    {
        new TrainingCard {
            Id = 1,
            Title = "Advanced React Development",
            Instructor = "John Smith",
            Category = "Web Development",
            Status = "On Going",
            ImageUrl = "react-training-2.svg",
            Rating = 4.8,
            ReviewCount = 324,
            Description = "Master React hooks, context API, and advanced state management techniques."
        },
        new TrainingCard {
            Id = 2,
            Title = "Machine Learning Fundamentals",
            Instructor = "Sarah Johnson",
            Category = "Data Science",
            Status = "",
            ImageUrl = "python-training.svg",
            Rating = 4.9,
            ReviewCount = 189,
            Description = "Introduction to machine learning algorithms and Python implementations."
        },
        new TrainingCard {
            Id = 3,
            Title = "UX/UI Design Mastery",
            Instructor = "Mike Davis",
            Category = "Design",
            Status = "",
            ImageUrl = "ui-ux-training.svg",
            Rating = 4.7,
            ReviewCount = 156,
            Description = "Learn user-centered design principles and modern UI techniques."
        },
        new TrainingCard {
            Id = 4,
            Title = "Digital Marketing Strategy",
            Instructor = "Emily Chen",
            Category = "Marketing",
            Status = "",
            ImageUrl = "marketing-training.svg",
            Rating = 4.5,
            ReviewCount = 98,
            Description = "Comprehensive digital marketing course covering SEO, social media, and analytics."
        },
        new TrainingCard {
            Id = 5,
            Title = "AWS Cloud Architecture",
            Instructor = "David Wilson",
            Category = "Cloud Computing",
            Status = "",
            ImageUrl = "aws-cloud-training.svg",
            Rating = 4.6,
            ReviewCount = 203,
            Description = "Design and deploy scalable applications on AWS cloud infrastructure."
        },
        new TrainingCard {
            Id = 6,
            Title = "Ethical Hacking Basics",
            Instructor = "Alex Rodriguez",
            Category = "Cybersecurity",
            Status = "",
            ImageUrl = "cybersecurity-training.svg",
            Rating = 4.8,
            ReviewCount = 145,
            Description = "Introduction to penetration testing and security best practices."
        },
        new TrainingCard {
            Id = 7,
            Title = "Node.js Backend Development",
            Instructor = "Chris Taylor",
            Category = "Web Development",
            Status = "New",
            ImageUrl = "nodejs-training.svg",
            Rating = 4.7,
            ReviewCount = 112,
            Description = "Build scalable backend services with Node.js and Express."
        },
        new TrainingCard {
            Id = 8,
            Title = "Data Visualization with Python",
            Instructor = "Maria Garcia",
            Category = "Data Science",
            Status = "",
            ImageUrl = "data-viz-training.svg",
            Rating = 4.9,
            ReviewCount = 87,
            Description = "Create stunning visualizations with Matplotlib, Seaborn, and Plotly."
        },
        new TrainingCard {
            Id = 9,
            Title = "Mobile App Design",
            Instructor = "James Wilson",
            Category = "Design",
            Status = "",
            ImageUrl = "mobile-design-training.svg",
            Rating = 4.6,
            ReviewCount = 76,
            Description = "Design principles for iOS and Android mobile applications."
        },
        new TrainingCard {
            Id = 10,
            Title = "Content Marketing",
            Instructor = "Lisa Brown",
            Category = "Marketing",
            Status = "",
            ImageUrl = "content-marketing-training.svg",
            Rating = 4.4,
            ReviewCount = 65,
            Description = "Create engaging content that drives traffic and conversions."
        },
        new TrainingCard {
            Id = 11,
            Title = "Google Cloud Fundamentals",
            Instructor = "Robert Kim",
            Category = "Cloud Computing",
            Status = "",
            ImageUrl = "gcp-training.svg",
            Rating = 4.5,
            ReviewCount = 92,
            Description = "Introduction to Google Cloud Platform services and architecture."
        },
        new TrainingCard {
            Id = 12,
            Title = "Network Security Essentials",
            Instructor = "Patricia Lee",
            Category = "Cybersecurity",
            Status = "",
            ImageUrl = "network-security-training.svg",
            Rating = 4.7,
            ReviewCount = 118,
            Description = "Protect networks from threats and vulnerabilities."
        },
        new TrainingCard {
            Id = 13,
            Title = "Vue.js Frontend Development",
            Instructor = "Thomas Clark",
            Category = "Web Development",
            Status = "",
            ImageUrl = "vuejs-training.svg",
            Rating = 4.8,
            ReviewCount = 134,
            Description = "Build modern web applications with Vue.js framework."
        },
        new TrainingCard {
            Id = 14,
            Title = "Deep Learning with Python",
            Instructor = "Jennifer Adams",
            Category = "Data Science",
            Status = "",
            ImageUrl = "deep-learning-training.svg",
            Rating = 4.9,
            ReviewCount = 156,
            Description = "Implement neural networks using TensorFlow and Keras."
        },
        new TrainingCard {
            Id = 15,
            Title = "Advanced CSS Techniques",
            Instructor = "Daniel White",
            Category = "Web Development",
            Status = "",
            ImageUrl = "css-training.svg",
            Rating = 4.6,
            ReviewCount = 89,
            Description = "Master CSS Grid, Flexbox, and modern layout techniques."
        }
    };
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
        public IActionResult EditRatings()
        {
            return View();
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