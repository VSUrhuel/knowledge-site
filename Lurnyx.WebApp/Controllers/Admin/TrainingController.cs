using AutoMapper;
using Lurnyx.Resources.Constants;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lurnyx.WebApp.Controllers.Admin
{
    [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
    [Route("Admin/[controller]/[action]")]
    public class TrainingController : ControllerBase<TrainingController>
    {
        private readonly ITrainingService _trainingService;

        /// <summary>
        /// Constructor
        /// </summary>
        public TrainingController(
            IHttpContextAccessor httpContextAccessor,
            ILoggerFactory loggerFactory,
            IConfiguration configuration,
            ITrainingService trainingService,
            IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _trainingService = trainingService ?? throw new ArgumentNullException(nameof(trainingService));
        }

        #region Create
        public async Task<IActionResult> Create()
        {
            try
            {
                var model = await _trainingService.GetCreateViewModelAsync();
                return View(model);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error loading the Create Training page.");
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
         public async Task<IActionResult> Create(TrainingDto training)
        {
            if (!ModelState.IsValid)
            {
                var vm = await _trainingService.GetCreateViewModelAsync();
                training.CategoryList = vm.CategoryList;
                return View(training);
            }   

            try
            {
                await _trainingService.AddTrainingAsync(training);
                TempData["ToastSuccess"] = $"Training '{training.Title}' created successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
                var vm = await _trainingService.GetCreateViewModelAsync();
                training.CategoryList = vm.CategoryList;
                return View(training);
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error creating training.");
                TempData["ToastError"] = Resources.Messages.Errors.GenericError;
                var vm = await _trainingService.GetCreateViewModelAsync();
                training.CategoryList = vm.CategoryList;
                return View(training);
            }
        }
        #endregion

        #region Read
        public async Task<IActionResult> Index(string searchQuery, int? categoryId, int? rating, int page = 1)
        {
            try
            {
                // Pass all filter parameters to the service
                var paginatedTrainings = await _trainingService.GetPaginatedTrainingsAsync(page, Const.CardsPageSize, searchQuery, categoryId, rating);

                // Populate ViewData for filter dropdowns
                ViewData["TrainingCategories"] = await _trainingService.GetTrainingCategoriesAsSelectListAsync(categoryId);
                ViewData["Ratings"] = new SelectList(
                    new[] {
                        new { Value = 1, Text = "1+ Star Rating" },
                        new { Value = 2, Text = "2+ Stars Rating" },
                        new { Value = 3, Text = "3+ Stars Rating" },
                        new { Value = 4, Text = "4+ Stars Rating" },
                        new { Value = 5, Text = "5 Star Rating" }
                    }, "Value", "Text", rating);
                
                ViewData["CurrentSearch"] = searchQuery;

                return View(paginatedTrainings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading trainings index page.");
                TempData["ToastError"] = "An unexpected error occurred while loading trainings.";
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                await _trainingService.IncrementViewCountAsync(id);
                var training = await _trainingService.GetTrainingByIdAsync(id);
                return View(training);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error loading training details for ID {TrainingId}", id);
                TempData["ToastError"] = "An unexpected error occurred.";
                return RedirectToAction(nameof(Index));
            }
        }
        #endregion

        #region Update
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var training = await _trainingService.GetTrainingByIdAsync(id);
                return View(training);
            }
            catch(KeyNotFoundException)
            {
                return NotFound();
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error loading training for editing. ID: {TrainingId}", id);
                TempData["ToastError"] = "An unexpected error occurred.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TrainingDto model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                var vm = await _trainingService.GetCreateViewModelAsync();
                model.CategoryList = vm.CategoryList;
                return View(model);
            }
            
            try
            {
                await _trainingService.UpdateTrainingAsync(model);
                TempData["ToastSuccess"] = "Training updated successfully.";
                return RedirectToAction(nameof(Details), new { id = model.Id });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating training. ID: {TrainingId}", model.Id);
                TempData["ToastError"] = "An unexpected error occurred while updating the training.";

                var errorVm = await _trainingService.GetCreateViewModelAsync();
                model.CategoryList = errorVm.CategoryList;
                return View(model);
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
                await _trainingService.DeleteTrainingAsync(id);
                TempData["ToastSuccess"] = "Training and its topics were deleted successfully.";
            }
            catch (KeyNotFoundException)
            {
                TempData["ToastError"] = "Training not found.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting training. ID: {TrainingId}", id);
                TempData["ToastError"] = "An unexpected error occurred while deleting the training.";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
