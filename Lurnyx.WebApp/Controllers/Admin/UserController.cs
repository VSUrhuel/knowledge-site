using AutoMapper;
using Lurnyx.Resources.Constants;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.WebApp.Controllers.Admin
{
    [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
    public class UserController : ControllerBase<HomeController>
    {
        private readonly IUserService _userService;
        /// <summary>
        /// Constructor
        /// </summary>
        public UserController(IHttpContextAccessor httpContextAccessor,
                              ILoggerFactory loggerFactory,
                              IConfiguration configuration,
                              IUserService userService,
                              IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _userService = userService;
        }

        #region Create
        public IActionResult Create()
        {
            return View(new UserViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserViewModel model)
        {
            try
            {
                await _userService.AddNewUserAsync(model);
                TempData["ToastSuccess"] = "User created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidDataException ex)
            {
                TempData["ToastError"] = ex.Message;
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating new user.");
                TempData["ToastError"] = "An unexpected error occurred while creating the user.";
                return View(model);
            }
        }

        #endregion

        #region Read
        public async Task<IActionResult> Index(string searchQuery, string userRoleFilter, int page = 1)
        {
            try
            {
                Enum.TryParse<UserRole>(userRoleFilter, true, out var roleEnum);

                // Pass the filters to the service
                var paginatedUsers = await _userService.GetPaginatedUsersAsync(page, Const.PageSize, searchQuery, roleEnum);

                ViewData["CurrentSearch"] = searchQuery;
                ViewData["CurrentRoleFilter"] = userRoleFilter;

                return View(paginatedUsers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching users for admin panel.");
                TempData["ToastError"] = "An unexpected error occurred while fetching users.";
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(id);
                return View(user);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching details for User ID {UserId}", id);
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
                var user = await _userService.GetUserByIdAsync(id);
                return View(user);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user for editing. ID: {UserId}", id);
                TempData["ToastError"] = "An unexpected error occurred.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserViewModel userViewModel)
        {
            if (id != userViewModel.Id)
            {
                return BadRequest();
            }

            try
            {
                await _userService.UpdateUserAsync(userViewModel);
                TempData["ToastSuccess"] = "User updated successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user. ID: {UserId}", id);
                TempData["ToastError"] = "An unexpected error occurred while updating the user.";
                return View(userViewModel);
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
                await _userService.DeleteUserAsync(id);
                TempData["ToastSuccess"] = "User deleted successfully.";
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user. ID: {UserId}", id);
                TempData["ToastError"] = "An unexpected error occurred while deleting the user.";
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
