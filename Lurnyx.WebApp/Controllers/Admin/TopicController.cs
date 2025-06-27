using AutoMapper;
using Lurnyx.Resources.Constants;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.WebApp.Controllers.Admin
{
    public class TopicController : ControllerBase<HomeController>
    {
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

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Index(int page = 1)
        {
            try
            {
                var topics = _topicService.GetAllTopics();
                var paginatedTopics = topics
                    .Skip((page - 1) * Const.CardsPageSize)
                    .Take(Const.CardsPageSize)
                    .ToList();

                var model = new Lurnyx.WebApp.Models.PaginationModel<TopicViewModel>
                {
                    Items = paginatedTopics,
                    CurrentPage = page,
                    PageSize = Const.CardsPageSize,
                    TotalCount = topics.Count
                };

                return View(model);
            }
            catch
            {
                TempData["ToastError"] = "Error loading topics";
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Edit(int id)
        {
            try
            {
                var topic = _topicService.GetTopicById(id);
                if (topic == null)
                {
                    TempData["ToastError"] = "Topic not found";
                    return RedirectToAction(nameof(Index));
                }
                return View(topic);
            }
            catch
            {
                TempData["ToastError"] = "Error loading topic for editing";
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        [HttpPost]
        public IActionResult Edit(TopicViewModel model)
        {
            try
            {
                _topicService.UpdateTopic(model);
                TempData["ToastSuccess"] = "Topic updated successfully";
                return RedirectToAction(nameof(Index), "Topic");
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
            }
            catch
            {
                TempData["ToastError"] = "Error updating topic";
            }
            return View(model);
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Details(int id)
        {
            try
            {
                var topic = _topicService.GetTopicById(id);
                if (topic == null)
                {
                    TempData["ToastError"] = "Topic not found";
                    return RedirectToAction(nameof(Index));
                }
                return View(topic);
            }
            catch
            {
                TempData["ToastError"] = "Error loading topic details";
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Create()
        {
            try
            {
                var vm = _topicService.GetCreateViewModel();
                return View(vm);
            }
            catch
            {
                TempData["ToastError"] = "Error loading create form";
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        [HttpPost]
        public IActionResult Create(TopicViewModel model)
        {
            try
            {
                _topicService.AddTopic(model);
                TempData["ToastSuccess"] = "Topic created successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
            }
            catch
            {
                TempData["ToastError"] = "Error creating topic";
            }
            return View(model);
        }
    }
}