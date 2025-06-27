using AutoMapper;
using Lurnyx.Services.Interfaces;
using Lurnyx.WebApp.Models;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Mvc;
using Lurnyx.Resources.Constants;
using UserViewModel = Lurnyx.Services.ServiceModels.UserViewModel;
using Microsoft.AspNetCore.Authorization;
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
        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Index(int page = 1)
        {
            try
            {
                var users = _userService.GetUsersExceptSuperAdmin();

                var paginatedUsers = users
                .Skip((page - 1) * Const.PageSize)
                .Take(Const.PageSize)
                .ToList();

                var model = new PaginationModel<UserViewModel>
                {
                    Items = paginatedUsers,
                    CurrentPage = page,
                    PageSize = Const.PageSize,
                    TotalCount = users.Count()
                };
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        // GET: UserController/Details/5
        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Details(int id)
        {
            try
            {
                var user = _userService.GetUserById(id);
                return View(user);
            }
            catch (Exception ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        // GET: UserController/Create
        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        public IActionResult Create()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        // POST: UserController/Create
        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        [HttpPost]
        public IActionResult Create(UserViewModel model)
        {
            try
            {
                _userService.AddNewUser(model);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        // GET: UserController/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var user = _userService.GetUserById(id);
                return View(user);
            }
            catch (Exception ex)
            {
                TempData["ToastError"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        // POST: UserController/Edit/5
        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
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
        [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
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
