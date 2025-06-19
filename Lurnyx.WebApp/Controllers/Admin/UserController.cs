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
using OldUserViewModel = Lurnyx.WebApp.Models.UserAccountViewModel;
using UserViewModel = Lurnyx.Services.ServiceModels.UserViewModel;
namespace Lurnyx.WebApp.Controllers.Admin
{
    
    
    public class UserController : ControllerBase<HomeController>
    {
        private readonly IUserService _userService;
        private static  List<OldUserViewModel> _users =  new List<OldUserViewModel>
            {
                new OldUserViewModel { Id = 1, Email = "admin@example.com", FirstName = "John", LastName = "Doe", UpdatedAt = DateTime.Now.AddDays(-5), Role = UserRole.ADMIN, CreatedAt = DateTime.Now.AddDays(-10) },
                new OldUserViewModel { Id = 2, Email = "super.admin@example.com", FirstName = "Jane", LastName = "Smith", UpdatedAt = DateTime.Now.AddDays(-2), Role = UserRole.SUPER_ADMIN, CreatedAt = DateTime.Now.AddDays(-15) },
                new OldUserViewModel { Id = 3, Email = "user1@example.com", FirstName = "Michael", LastName = "Johnson", UpdatedAt = DateTime.Now.AddDays(-1), Role = UserRole.USER, CreatedAt = DateTime.Now.AddDays(-20) },
                new OldUserViewModel { Id = 4, Email = "user2@example.com", FirstName = "Emily", LastName = "Williams", UpdatedAt = DateTime.Now.AddHours(-12), Role = UserRole.USER, CreatedAt = DateTime.Now.AddDays(-25) },
                new OldUserViewModel { Id = 5, Email = "manager@example.com", FirstName = "Robert", LastName = "Brown", UpdatedAt = DateTime.Now.AddHours(-6), Role = UserRole.ADMIN, CreatedAt = DateTime.Now.AddDays(-30) }
            };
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
            var user = _userService.GetAllUsers().FirstOrDefault(u => u.Id == id);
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
                var user = _users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                {
                    return NotFound();
                }
                _users.Remove(user);
                
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
