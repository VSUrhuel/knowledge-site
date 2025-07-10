using AutoMapper;
using Lurnyx.Resources.Constants;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lurnyx.WebApp.Controllers.Admin
{
    [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
    [Route("Admin/[controller]/[action]")]
    public class TrainingCategoryController : ControllerBase<TrainingCategoryController>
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
                var trainingCat = new TrainingCategoryDto();
                return View(trainingCat);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error navigating to create training category page.");
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainingCategoryDto trainingCategory)
        {
            try
            {
                await _trainingCategoryService.AddTrainingCategoryAsync(trainingCategory);
                TempData["ToastSuccess"] = $"Category '{trainingCategory.Name}' created successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error creating training category.");
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
            }

            return View(trainingCategory);
        }

        #endregion


        #region Read
        public async Task<IActionResult> Index(string searchQuery, int page = 1)
        {
            try
            {
                var paginatedData = await _trainingCategoryService.GetPaginatedTrainingCategoriesAsync(page, Const.CardsPageSize, searchQuery);
                
                ViewData["CurrentFilter"] = searchQuery;
                
                return View(paginatedData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching training categories.");
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var trainingCategory = await _trainingCategoryService.GetTrainingCategoryByIdAsync(id);
                return View(trainingCategory);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching details for training category ID {id}.");
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                return RedirectToAction(nameof(Index));
            }   
        }

        #endregion

        #region Update
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var trainingCategory = await _trainingCategoryService.GetTrainingCategoryByIdAsync(id);
                return View(trainingCategory);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading edit page for training category ID {id}.");
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TrainingCategoryDto trainingCategory)
        {
            try
            {
                await _trainingCategoryService.UpdateTrainingCategoryAsync(trainingCategory);
                TempData["ToastSuccess"] = $"Category '{trainingCategory.Name}' updated successfully";
                return RedirectToAction(nameof(Details), new { id = trainingCategory.Id });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error updating training category.");
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                return View(trainingCategory);
            }
        }

        #endregion

        #region Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existingCategory = await _trainingCategoryService.GetTrainingCategoryByIdAsync(id);
                await _trainingCategoryService.DeleteTrainingCategoryAsync(id); 
                TempData["ToastSuccess"] = $"Category '{existingCategory.Name}' deleted successfully";
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting training category ID {id}.");
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
