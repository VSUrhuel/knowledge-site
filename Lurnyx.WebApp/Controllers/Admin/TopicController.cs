using AutoMapper;
using Lurnyx.Resources.Constants;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Models;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lurnyx.WebApp.Controllers.Admin
{
    [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
    public class TopicController : ControllerBase<HomeController>
    {
        #region Fields and Constructor
        private readonly ITopicService _topicService;

        public TopicController(
            IHttpContextAccessor httpContextAccessor,
            ILoggerFactory loggerFactory,
            IConfiguration configuration,
            ITopicService topicService,
            IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _topicService = topicService ?? throw new ArgumentNullException(nameof(topicService));
        }
        #endregion

        #region Create
        public async Task<IActionResult> Create()
        {
            try
            {
                var vm = await _topicService.GetCreateViewModelAsync();
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading the create topic form.");
                TempData["ToastError"] = "An unexpected error occurred.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TopicViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var createViewModel = await _topicService.GetCreateViewModelAsync();
                model.TrainingList = createViewModel.TrainingList;
                return View(model);
            }

            try
            {
                await _topicService.AddTopicAsync(model);
                TempData["ToastSuccess"] = "Topic created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating topic.");
                TempData["ToastError"] = "An unexpected error occurred while creating the topic.";
            }

            var vm = await _topicService.GetCreateViewModelAsync();
            model.TrainingList = vm.TrainingList;
            return View(model);
        }
        #endregion

        #region Read
        public async Task<IActionResult> Index(int page = 1)
        {
            try
            {
                var topics = await _topicService.GetAllTopicsAsync();
                var paginatedTopics = topics
                    .Skip((page - 1) * Const.CardsPageSize)
                    .Take(Const.CardsPageSize)
                    .ToList();

                var model = new PaginationModel<TopicViewModel>
                {
                    Items = paginatedTopics,
                    CurrentPage = page,
                    PageSize = Const.CardsPageSize,
                    TotalCount = topics.Count
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading topics index page.");
                TempData["ToastError"] = "An unexpected error occurred while loading topics.";
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }
        }

         public async Task<IActionResult> Details(int id)
        {
            try
            {
                // Increment view count before fetching the topic details
                await _topicService.IncrementViewCountAsync(id);
                
                var topic = await _topicService.GetTopicByIdAsync(id);
                if (topic == null)
                {
                    TempData["ToastError"] = "Topic not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View(topic);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading topic details for ID {TopicId}", id);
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
                var topic = await _topicService.GetTopicByIdAsync(id);
                if (topic == null)
                {
                    TempData["ToastError"] = "Topic not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View(topic);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading topic for editing. ID: {TopicId}", id);
                TempData["ToastError"] = "An unexpected error occurred.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TopicViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                var createViewModel = await _topicService.GetCreateViewModelAsync();
                model.TrainingList = createViewModel.TrainingList;
                return View(model);
            }

            try
            {
                await _topicService.UpdateTopicAsync(model);
                TempData["ToastSuccess"] = "Topic updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating topic. ID: {TopicId}", model.Id);
                TempData["ToastError"] = "An unexpected error occurred while updating the topic.";
            }
            
            var vm = await _topicService.GetCreateViewModelAsync();
            model.TrainingList = vm.TrainingList;
            return View(model);
        }
        #endregion

        #region Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _topicService.DeleteTopicAsync(id);
                TempData["ToastSuccess"] = "Topic deleted successfully.";
            }
            catch (KeyNotFoundException)
            {
                TempData["ToastError"] = "Topic not found.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting topic. ID: {TopicId}", id);
                TempData["ToastError"] = "An unexpected error occurred while deleting the topic.";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
