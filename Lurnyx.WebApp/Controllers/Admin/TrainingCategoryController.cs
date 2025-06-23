using AutoMapper;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.IO;
using static Lurnyx.Resources.Constants.Enums;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.Resources.Constants;
using Lurnyx.WebApp.Models;

namespace Lurnyx.WebApp.Controllers.Admin
{
    public class TrainingCategoryController : ControllerBase<HomeController>
    {
        private readonly ITrainingCategoryService _trainingCategoryService;
       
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
                              ITrainingCategoryService trainingCategoryService,
                              IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _trainingCategoryService = trainingCategoryService;
        }
        // GET: UserController
        public IActionResult Index(int page = 1)
        {
            var trainingCategories = _trainingCategoryService.GetAllTrainingCategories();
            var paginatedTrainingCategories = trainingCategories.Skip((page - 1) * Const.CardsPageSize).Take(Const.CardsPageSize).ToList();

            var model = new PaginationModel<TrainingCategoryViewModel>
            {
                Items = paginatedTrainingCategories,
                CurrentPage = page,
                PageSize = Const.CardsPageSize,
                TotalCount = trainingCategories.Count()
            };
            return View(model);
        }

        // GET: UserController/Details/5
        public IActionResult Details(int id)
        {
            var trainingCategory = _trainingCategoryService.GetTrainingCategoryById(id);
            if (trainingCategory == null )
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
            _trainingCategoryService.AddTrainingCategory(trainingCategory);
            return RedirectToAction(nameof(Index));
        }

         // GET: UserController/Edit/5
        public IActionResult Edit(int id)
        {
            var trainingCategory = _trainingCategoryService.GetTrainingCategoryById(id);
            if (trainingCategory == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(trainingCategory);
        }

        [HttpPost]
        public IActionResult Edit(TrainingCategoryViewModel trainingCategory)
        {
            _trainingCategoryService.UpdateTrainingCategory(trainingCategory);
            return RedirectToAction(nameof(Index));
        }

        // POST: UserController/Delete/5
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var existingCategory = _trainingCategoryService.GetTrainingCategoryById(id);
            if (existingCategory != null)
            {
                _trainingCategoryService.DeleteTrainingCategory(id);
            }
            return RedirectToAction(nameof(Index));
        }    
    }
}
