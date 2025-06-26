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
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.WebApp.Controllers.Admin
{
    public class TrainingController : ControllerBase<HomeController>
    {
        private readonly ITrainingService _trainingService;

        public TrainingController(
            IHttpContextAccessor httpContextAccessor,
            ILoggerFactory loggerFactory,
            IConfiguration configuration,
            ITrainingService trainingService,
            ITrainingCategoryService trainingCategoryService,
            IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
           _trainingService = trainingService ?? throw new ArgumentNullException(nameof(trainingService));
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Index(int page = 1)
        {
            try
            {
                var trainings = _trainingService.GetAllTrainings();
                var paginatedTrainings = trainings
                    .Skip((page - 1) * Const.CardsPageSize)
                    .Take(Const.CardsPageSize)
                    .ToList();

                var model = new Lurnyx.WebApp.Models.PaginationModel<TrainingViewModel>
                {
                    Items = paginatedTrainings,
                    CurrentPage = page,
                    PageSize = Const.CardsPageSize,
                    TotalCount = trainings.Count
                };

                return View(model);
            }
            catch
            {
                TempData["ToastError"] = "Error loading trainings";
                return RedirectToAction("Index");
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Details(int id)
        {
            try
            {
                var training = _trainingService.GetTrainingById(id);
                return View(training);
            }
            catch
            {
                TempData["ToastError"] = "Error loading training details";
                return RedirectToAction("Index");
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Create()
        {
            try
            {
                var vm = _trainingService.GetCreateViewModel();
                return View(vm);
            }
            catch
            {
                TempData["ToastError"] = "Error loading create form";
                return RedirectToAction("Index");
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        [HttpPost]
        public IActionResult Create(TrainingViewModel training)
        {
            try
            {
                _trainingService.AddTraining(training);
                TempData["ToastSuccess"] = "Training created successfully";
                return RedirectToAction("Index");
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
            }
            catch 
            {
                TempData["ToastError"] = "Error creating training";
            }

            return View(training);
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Edit(int id)
        {
            try
            {
                var training = _trainingService.GetTrainingById(id);
                return View(training);
            }
            catch 
            {
                TempData["ToastError"] = "Error loading training";
                return RedirectToAction("Index");
            }
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        [HttpPost]
        public IActionResult Edit(TrainingViewModel training)
        {
            try
            {
                _trainingService.UpdateTraining(training);
                TempData["ToastSuccess"] = "Training updated successfully";
                return RedirectToAction("Index");
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
            }
            catch 
            {
                TempData["ToastError"] = "Error updating training";
            }

            return View(training);
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _trainingService.DeleteTraining(id);
                TempData["ToastSuccess"] = "Training deleted successfully";
                return RedirectToAction("Index");
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
            }
            catch 
            {
                TempData["ToastError"] = "Error deleting training";
            }

            return RedirectToAction("Index");
        }
    }
}