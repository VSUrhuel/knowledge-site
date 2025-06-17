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
            var training = _trainings.FirstOrDefault(t => t.Id == id);
            if (training == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(training);
        }

        public IActionResult Create()
        {
            return View(new TrainingViewModel());
        }

        [HttpPost]
        public IActionResult Create(TrainingViewModel training)
        {
            if(ModelState.IsValid)
            {
                training.Id = _trainings.Count+1;
                training.CreatedAt = DateTime.Now;
                training.UpdatedAt = DateTime.Now;
                _trainings.Add(training);
                return RedirectToAction("Index");
            }
            return View(training);
        }
        public IActionResult Edit(int id)
        {
            var training = _trainings.FirstOrDefault(t => t.Id == id);
            if (training == null)
            {
                return NotFound();
            }
            return View(training);
        }

        // Saving of Image was not yet implemented for the meantime
        [HttpPost]
        public IActionResult Edit(int id, TrainingViewModel training)
        {
            if(ModelState.IsValid)
            {
                var existingTraining = _trainings.FirstOrDefault(t => t.Id == id);
                if(existingTraining != null)
                {
                    existingTraining.Title = training.Title;
                    existingTraining.Description = training.Description;
                    existingTraining.UpdatedAt = DateTime.Now;
                    // Logic for saving the image is here
                    return RedirectToAction("Index");
                }
                
            }
            return View(training);
        }

        [HttpPost]
        public IActionResult Delete(int id, TrainingViewModel training)
        {
            var existingTraining = _trainings.FirstOrDefault(t => t.Id == id);
            if(existingTraining != null)
            {
                _trainings.Remove(existingTraining);
            }
            return RedirectToAction("Index");
        }
    }

}