using AutoMapper;
using Lurnyx.Resources.Constants;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Models;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Threading.Tasks;
using static Lurnyx.Resources.Constants.Enums;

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

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Index(int page = 1)
        {
            try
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
            catch
            {
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                return RedirectToAction("Index");
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Details(int id)
        {
            try
            {
                var trainingCategory = _trainingCategoryService.GetTrainingCategoryById(id);
                return View(trainingCategory);
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                return RedirectToAction(nameof(Index));
            }   
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Create()
        {
            try
            {
                var trainingCat = new TrainingCategoryViewModel();
                return View(trainingCat);
            }
            catch 
            {
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        [HttpPost]
        public IActionResult Create(TrainingCategoryViewModel trainingCategory)
        {
            try
            {
                _trainingCategoryService.AddTrainingCategory(trainingCategory);
                TempData["ToastSuccess"] = $"Category '{trainingCategory.Name}' created successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch 
            {
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Edit(int id)
        {
            try
            {
                var trainingCategory = _trainingCategoryService.GetTrainingCategoryById(id);
                return View(trainingCategory);
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch 
            {
                TempData["ToastError"] = "Error occured. Please try again later";
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        [HttpPost]
        public IActionResult Edit(TrainingCategoryViewModel trainingCategory)
        {
            try
            {
                _trainingCategoryService.UpdateTrainingCategory(trainingCategory);
                TempData["ToastSuccess"] = $"Category '{trainingCategory.Name}' updated successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch 
            {
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                var existingCategory = _trainingCategoryService.GetTrainingCategoryById(id);
                TempData["ToastSuccess"] = $"Category '{existingCategory.Name}' deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
