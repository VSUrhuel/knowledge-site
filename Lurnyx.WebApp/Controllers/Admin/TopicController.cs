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
    public class TopicController : ControllerBase<HomeController>
    {

        private static List<TopicViewModel> _topics = new List<TopicViewModel>
        {
            new TopicViewModel { Id = 1, Title = "Introduction to Programming", Description = "Learn the basics of programming.", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = 1, UpdatedBy = 1, TrainingId = 1 },
            new TopicViewModel { Id = 2, Title = "Advanced Data Science", Description = "Deep dive into data science techniques.", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = 1, UpdatedBy = 1, TrainingId = 2 },
            new TopicViewModel { Id = 3, Title = "Web Development Essentials", Description = "Build modern web applications.", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = 1, UpdatedBy = 1, TrainingId = 3 },
            new TopicViewModel { Id = 4, Title = "Mobile App Development", Description = "Create mobile applications for Android and iOS.", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = 1, UpdatedBy = 1, TrainingId = 4 },
            new TopicViewModel { Id = 5, Title = "Machine Learning Basics", Description = "Learn the fundamentals of machine learning.", CoverImage = String.Empty, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = 1, UpdatedBy = 1, TrainingId = 5 }
        };

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="httpContextAccessor"></param>
        /// <param name="loggerFactory"></param>
        /// <param name="configuration"></param>
        /// <param name="localizer"></param>
        /// <param name="mapper"></param>
        public TopicController(IHttpContextAccessor httpContextAccessor,
                              ILoggerFactory loggerFactory,
                              IConfiguration configuration,
                              IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {

        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Edit(int id)
        {
            var topic = _topics.FirstOrDefault(t => t.Id == id);
            if (topic == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(topic);
        }

        public IActionResult Details(int id)
        {
            var topic = _topics.FirstOrDefault(t => t.Id == id);
            if (topic == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(topic);
        }  
        
        public IActionResult Create()
        {
            return View(new TopicViewModel());
        }   
    }
}