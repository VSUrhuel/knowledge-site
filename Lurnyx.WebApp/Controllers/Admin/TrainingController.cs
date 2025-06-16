using AutoMapper;
using Lurnyx.WebApp.Models;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.IO;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.WebApp.Controllers.Admin
{
    public class TrainingController : ControllerBase<HomeController>
    {

        private static List<TrainingViewModel> _trainings = new List<TrainingViewModel>
        {
            new TrainingViewModel { Id = 1, Title = "Introduction to Programming", Description = "Learn the basics of programming.", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CategoryName = "Programming", AverageRating = 4.5f, Difficulty = TrainingDifficulty.BEGINNER},
            new TrainingViewModel { Id = 2, Title = "Advanced Data Science", Description = "Deep dive into data science techniques.", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CategoryName = "Data Science", AverageRating = 4.8f, Difficulty = TrainingDifficulty.ADVANCED},
            new TrainingViewModel { Id = 3, Title = "Web Development Essentials", Description = "Build modern web applications.", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CategoryName = "Web Development", AverageRating = 4.2f, Difficulty = TrainingDifficulty.INTERMEDIATE},
            new TrainingViewModel { Id = 4, Title = "Mobile App Development", Description = "Create mobile applications for Android and iOS.", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CategoryName = "Mobile Development", AverageRating = 4.6f, Difficulty = TrainingDifficulty.INTERMEDIATE},
            new TrainingViewModel { Id = 5, Title = "Machine Learning Basics", Description = "Learn the fundamentals of machine learning.", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now,  CategoryName = "Machine Learning", AverageRating = 4.7f, Difficulty = TrainingDifficulty.BEGINNER}
        };

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="httpContextAccessor"></param>
        /// <param name="loggerFactory"></param>
        /// <param name="configuration"></param>
        /// <param name="localizer"></param>
        /// <param name="mapper"></param>
        public TrainingController(IHttpContextAccessor httpContextAccessor,
                              ILoggerFactory loggerFactory,
                              IConfiguration configuration,
                              IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {

        }
        // GET: UserController
        public IActionResult Index()
        {

            return View(_trainings);
        }

        // GET: UserController/Details/5
        public IActionResult Details(int id)
        {
            // Placeholder for details logic
            return View();
        }
    }

}