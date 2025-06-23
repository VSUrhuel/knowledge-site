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
using Lurnyx.Resources.Constants;
using Lurnyx.Services.ServiceModels;

namespace Lurnyx.WebApp.Controllers.Admin
{
    public class TrainingController : ControllerBase<HomeController>
    {

        private readonly ITrainingService _trainingService;


        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="httpContextAccessor"></param>
        /// <param name="loggerFactory"></param>
        /// <param name="configuration"></param>
        /// <param name="localizer"></param>
        /// <param name="mapper"></param>
        public TrainingController(IHttpContextAccessor httpContextAccessor,
                              ILoggerFactory loggerFactory,
                              IConfiguration configuration,
                              ITrainingService trainingService,
                              IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _trainingService = trainingService;
        }

        public IActionResult Index(int page = 1)
        {
            try
            {
                var trainings = _trainingService.GetAllTrainings();
                var paginatedTrainings = trainings.Skip((page - 1) * Const.CardsPageSize).Take(Const.CardsPageSize).ToList();
                var model = new Lurnyx.WebApp.Models.PaginationModel<TrainingViewModel>
                {
                    Items = paginatedTrainings,
                    CurrentPage = page,
                    PageSize = Const.CardsPageSize,
                    TotalCount = trainings.Count
                };
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ToastError"] = ex.Message;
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
            catch (Exception ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        public IActionResult Create()
        {
            try
            {
                return View(new TrainingViewModel());
            }
            catch (Exception ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Create(TrainingViewModel training)
        {
            try
            {
                _trainingService.AddTraining(training);
                return RedirectToAction("Index");
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
                return View(training);
            }
            catch (Exception ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction("Index");
            }
        }
        public IActionResult Edit(int id)
        {
            try
            {
                var training = _trainingService.GetTrainingById(id);
                return View(training);
            }
            catch (Exception ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Edit(TrainingViewModel training)
        {
            try
            {
                _trainingService.UpdateTraining(training);
                return RedirectToAction("Index");
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
                return View(training);
            }
            catch (Exception ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _trainingService.DeleteTraining(id);
                return RedirectToAction("Index");
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction("Index");
            }
        }
    }

}