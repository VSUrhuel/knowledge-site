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
    [Route("Admin/[controller]/[action]")]
    public class UsersController : ControllerBase<UsersController>
    {
        private readonly IUserService _userService;
        private readonly IEmailService _emailService;
        /// <summary>
        /// Constructor
        /// </summary>
        public UsersController(IHttpContextAccessor httpContextAccessor,
                              ILoggerFactory loggerFactory,
                              IEmailService emailService,
                              IConfiguration configuration,
                              IUserService userService,
                              IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _userService = userService;
            _emailService = emailService;
        }

        #region Create
        public IActionResult Create()
        {
            return View(new UserDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserDto model)
        {
            try
            {
                await _userService.AddNewUserAsync(model);
                if (model.Role == UserRole.USER)
                {
                    var redirectLink = Url.Action("Login", "Account", "",Request.Scheme);
                    var subject = "Welcome to Lurnyx - Your Learning Journey Begins!";
                    var message = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 800px; margin: 0;'>
                        <h2 style='color: #2c3e50;'>Welcome to Lurnyx, {model.FirstName}!</h2>
    
                        <p>We're thrilled to have you join our community of lifelong learners. Here are your temporary login credentials:</p>
    
                        <div style='background: #f8f9fa; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                            <p><strong>Email:</strong> {model.Email}</p>
                            <p><strong>Password:</strong> defaultpass</p>
                        </div>
    
                        <p>
                            For security reasons, we strongly recommend resetting your password after first login at the user profile section
                        </p>
    
                        <a href='{redirectLink}' 
                           style='display: inline-block; background: #3498db; color: white; 
                                  padding: 10px 20px; text-decoration: none; border-radius: 5px; 
                                  margin: 15px 0;'>
                            Get Started Now
                        </a>
    
                        <h3 style='color: #2c3e50; margin-top: 25px;'>Getting Started Tips:</h3>
                        <ul>
                            <li>Explore different training categroies</li>
                            <li>Download learning resources</li>
                            <li>Customize your profile</li>
                        </ul>
                        </br>

                        <p>Happy learning!<br>
                        <strong>The Lurnyx Team</strong></p>
                        
                        <hr style='border: 0; border-top: 1px solid #eee; margin: 20px 0;'>
                        <p style='font-size: 12px; color: #7f8c8d;'>
                            For security reasons, never share your password. If you didn't request this account, 
                            please disiregard this.
                        </p>
                    </div>";
                    await _emailService.SendEmailAsync(model.Email, subject, message);
                }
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
        public async Task<IActionResult> Edit(int id, UserDto userViewModel)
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
