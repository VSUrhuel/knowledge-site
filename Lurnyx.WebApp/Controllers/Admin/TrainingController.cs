using AutoMapper;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static Lurnyx.Resources.Constants.Enums;
using Lurnyx.Services.Interfaces;
using Lurnyx.Resources.Constants;
using Lurnyx.Services.ServiceModels;

namespace Lurnyx.WebApp.Controllers.Admin
{
    public class TrainingController : ControllerBase<HomeController>
    {
        private readonly ITrainingService _trainingService;
        private readonly ITrainingCategoryService _trainingCategoryService;
        private readonly List<string> _trainingCategories;

        public TrainingController(
            IHttpContextAccessor httpContextAccessor,
            ILoggerFactory loggerFactory,
            IConfiguration configuration,
            ITrainingService trainingService,
            ITrainingCategoryService trainingCategoryService,
            IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _trainingService = trainingService ?? throw new ArgumentNullException(nameof(trainingService));
            _trainingCategoryService = trainingCategoryService ?? throw new ArgumentNullException(nameof(trainingCategoryService));
            
            _trainingCategories = _trainingCategoryService.GetAllTrainingCategories()
                .Select(tc => tc.Name)
                .ToList();
        }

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

        public IActionResult Create()
        {
            try
            {
                var vm = new TrainingViewModel { TrainingCatgories = _trainingCategories };
                return View(vm);
            }
            catch
            {
                TempData["ToastError"] = "Error loading create form";
                return RedirectToAction("Index");
            }
        }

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

            training.TrainingCatgories = _trainingCategories;
            return View(training);
        }

        public IActionResult Edit(int id)
        {
            try
            {
                var training = _trainingService.GetTrainingById(id);
                training.TrainingCatgories = _trainingCategories;
                return View(training);
            }
            catch 
            {
                TempData["ToastError"] = "Error loading training";
                return RedirectToAction("Index");
            }
        }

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

            training.TrainingCatgories = _trainingCategories;
            return View(training);
        }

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