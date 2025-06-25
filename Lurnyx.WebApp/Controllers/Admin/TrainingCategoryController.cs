using AutoMapper;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Mvc;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.Resources.Constants;
using Lurnyx.WebApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace Lurnyx.WebApp.Controllers.Admin
{
    public class TrainingCategoryController : ControllerBase<HomeController>
    {
        private readonly ITrainingCategoryService _trainingCategoryService;
       
        /// <summary>
        /// Constructor
        /// </summary>
        public TrainingCategoryController(IHttpContextAccessor httpContextAccessor,
                              ILoggerFactory loggerFactory,
                              IConfiguration configuration,
                              ITrainingCategoryService trainingCategoryService,
                              IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _trainingCategoryService = trainingCategoryService;
        }

                #region Create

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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainingCategoryViewModel trainingCategory)
        {
            try
            {
                // The service call is now awaited.
                await _trainingCategoryService.AddTrainingCategory(trainingCategory);
                TempData["ToastSuccess"] = $"Category '{trainingCategory.Name}' created successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
                // Return to the view with the model to show validation errors.
                return View(trainingCategory); 
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error creating training category.");
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                return View(trainingCategory);
            }
        }

        #endregion


        #region Read

        [Authorize(Roles = "SUPER_ADMIN,ADMIN,USER")]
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

        [Authorize(Roles = "SUPER_ADMIN,ADMIN,USER")]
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

        #endregion

        #region Update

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
            catch (Exception ex)
            {
                this._logger.LogError(ex, ex.Message);
                TempData["ToastError"] = "Error occured. Please try again later";
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TrainingCategoryViewModel trainingCategory)
        {
            try
            {
                // The service call is now awaited.
                await _trainingCategoryService.UpdateTrainingCategory(trainingCategory);
                TempData["ToastSuccess"] = $"Category '{trainingCategory.Name}' updated successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
                // Return to the view with the model to show validation errors.
                return View(trainingCategory); 
            }
            catch(Exception ex) 
            {
                this._logger.LogError(ex, "Error updating training category.");
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                return View(trainingCategory);
            }
        }

        #endregion

        #region Delete

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            try
            {
                var existingCategory = _trainingCategoryService.GetTrainingCategoryById(id);
                _trainingCategoryService.DeleteTrainingCategory(id); 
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

        #endregion
    }
}
