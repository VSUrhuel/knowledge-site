using AutoMapper;
using Lurnyx.WebApp.Models;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.IO;

namespace Lurnyx.WebApp.Controllers.Admin.User
{

    public class TrainingCategoryController : ControllerBase<HomeController>
    {
        private static List<TrainingCategoryViewModel> _trainingCategories = new List<TrainingCategoryViewModel>
        {
            new TrainingCategoryViewModel { Id = 1, Name = "Programming", Description = "Learn programming languages", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, TrainingCount = 10, TopicCount = 5 },
            new TrainingCategoryViewModel { Id = 2, Name = "Data Science", Description = "Explore data science concepts", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, TrainingCount = 8, TopicCount = 3 },
            new TrainingCategoryViewModel { Id = 3, Name = "Web Development", Description = "Build modern web applications", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, TrainingCount = 12, TopicCount = 6 },
            new TrainingCategoryViewModel { Id = 4, Name = "Mobile Development", Description = "Create mobile applications", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, TrainingCount = 6, TopicCount = 4 },
            new TrainingCategoryViewModel { Id = 5, Name = "Machine Learning", Description = "Learn machine learning techniques", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, TrainingCount = 7, TopicCount = 2 },
        };

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="httpContextAccessor"></param>
        /// <param name="loggerFactory"></param>
        /// <param name="configuration"></param>
        /// <param name="localizer"></param>
        /// <param name="mapper"></param>
        public TrainingCategoryController(IHttpContextAccessor httpContextAccessor,
                              ILoggerFactory loggerFactory,
                              IConfiguration configuration,
                              IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {

        }
        // GET: UserController
        public IActionResult Index()
        {
            return View(_trainingCategories);
        }

        // GET: UserController/Details/5
        public IActionResult Details(int id)
        {
            var trainingCategory = _trainingCategories.FirstOrDefault(t => t.Id == id);
            if (trainingCategory == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(trainingCategory);
        }

        // GET: UserController/Create
        public IActionResult Create()
        {
            var trainingCat = new TrainingCategoryViewModel();
            return View(trainingCat);
        }

        // POST: UserController/Create
        [HttpPost]

        public IActionResult Create(TrainingCategoryViewModel trainingCategory)
        {
            if (ModelState.IsValid)
            {
                // Simulate adding to database
                trainingCategory.Id = _trainingCategories.Count + 1;
                trainingCategory.CreatedAt = DateTime.Now;
                trainingCategory.UpdatedAt = DateTime.Now;
                _trainingCategories.Add(trainingCategory);
                return RedirectToAction(nameof(Index));
            }
            return View(trainingCategory);

        }

        // GET: UserController/Edit/5
        public IActionResult Edit(int id)
        {
            var trainingCategory = _trainingCategories.FirstOrDefault(t => t.Id == id);
            if (trainingCategory == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(trainingCategory);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainingCategoryViewModel trainingCategory)
        {
            if (ModelState.IsValid)
            {
                var existingCategory = _trainingCategories.FirstOrDefault(t => t.Id == id);
                if (existingCategory != null)
                {
                    existingCategory.Name = trainingCategory.Name;
                    existingCategory.Description = trainingCategory.Description;
                    existingCategory.UpdatedAt = DateTime.Now;
                    if (trainingCategory.ImageFile != null && trainingCategory.ImageFile.Length > 0)
                    {
                        existingCategory.CoverImage = await SaveImage(trainingCategory.ImageFile);
                    }
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(trainingCategory);
        }


        // POST: UserController/Delete/5
        [HttpPost]
        public IActionResult Delete(int id, TrainingCategoryViewModel trainingCategory)
        {
            var existingCategory = _trainingCategories.FirstOrDefault(t => t.Id == id);
            if (existingCategory != null)
            {
                _trainingCategories.Remove(existingCategory);
            }
            return RedirectToAction(nameof(Index));
        }
        
        private static async Task<string> SaveImage(IFormFile imageFile)
        {
            // Simulate saving the image and returning a URL
            // Temporary logic, saving it local
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", fileName);

            // Save file to server
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/img/{fileName}";
        }
        
        
    }
}
