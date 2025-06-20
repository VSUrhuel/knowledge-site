using AutoMapper;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Models;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using static Lurnyx.Resources.Constants.Enums;
using UserViewModel = Lurnyx.Services.ServiceModels.UserViewModel;
namespace Lurnyx.WebApp.Controllers.Admin
{
    public class UserController : ControllerBase<HomeController>
    {
        private readonly IUserService _userService;
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="httpContextAccessor"></param>
        /// <param name="loggerFactory"></param>
        /// <param name="configuration"></param>
        /// <param name="localizer"></param>
        /// <param name="mapper"></param>
        public UserController(IHttpContextAccessor httpContextAccessor,
                              ILoggerFactory loggerFactory,
                              IConfiguration configuration,
                              IUserService userService,
                              IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _userService = userService;
        }

        // GET: UserController
        public IActionResult Index()
        {   
            var users = _userService.GetAllUsers();
            return View(users);
        }

        // GET: UserController/Details/5
        public IActionResult Details(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: UserController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        public IActionResult Create(UserViewModel model)
        {
            _userService.AddNewUser(model);
            
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(model);
            }
        }

        // GET: UserController/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null)
            {
                return RedirectToAction(nameof(Index)); 
            }
            return View(user);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        public IActionResult Edit(int id, UserViewModel userViewModel)
        {
            try
            {
                _userService.UpdateUser(userViewModel);
                return RedirectToAction(nameof(Details), new { id }); 
            }
            catch
            {
                return View(userViewModel);
            }
        }  

        // POST: UserController/Delete/5
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                var user = _userService.GetUserById(id);
                if (user == null)
                {
                    return NotFound();
                }
                _userService.DeleteUser(id);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
