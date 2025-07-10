using AutoMapper;
using Lurnyx.Data.Models;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Authentication;
using Lurnyx.WebApp.Models;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lurnyx.WebApp.Controllers
{
    [Authorize(Roles = "SUPER_ADMIN,USER")]
    [Route("User/[controller]/[action]")]
    public class UserProfileController : ControllerBase<UserProfileController>
    {
        private readonly IUserService _userService;
        private readonly SignInManager _signInManager;

        public UserProfileController(
            IHttpContextAccessor httpContextAccessor,
            ILoggerFactory loggerFactory,
            IConfiguration configuration,
            IUserService userService,
            SignInManager signInManager,
            IMapper mapper = null)
            : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
            _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));
        }

        [HttpGet]
        public async Task<IActionResult> UserProfile()
        {
            try
            {
                var user = await _userService.GetCurrentUserDetailsAsync();
                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user profile.");
                TempData["ToastError"] = "An unexpected error occurred while loading your profile.";
                return RedirectToAction("Dashboard", "Home");
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditProfileInfo()
        {
            try
            {
                var user = await _userService.GetCurrentUserDetailsAsync();
                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user profile for editing.");
                TempData["ToastError"] = "An unexpected error occurred while loading your profile for editing.";
                return RedirectToAction(nameof(UserProfile));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfileInfo(UserDto userViewModel)
        {
            try
            {
                User updatedUser = await _userService.UpdateCurrentUserProfileAsync(userViewModel);
                await _signInManager.RefreshSignInAsync(updatedUser);
                TempData["ToastSuccess"] = "Profile updated successfully.";
                return RedirectToAction(nameof(UserProfile));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user profile.");
                TempData["ToastError"] = "An unexpected error occurred while updating your profile.";
                return RedirectToAction(nameof(UserProfile));
            }
        }

        [HttpGet]
        public async Task<IActionResult> ChangePhoto()
        {
            try
            {
                var user = await _userService.GetCurrentUserDetailsAsync();
                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading change photo page.");
                TempData["ToastError"] = "An unexpected error occurred while loading the page.";
                return RedirectToAction(nameof(UserProfile));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePhoto(UserDto model)
        {
            try
            {
                User updatedUser = await _userService.UpdateCurrentUserProfileAsync(model);
                await _signInManager.RefreshSignInAsync(updatedUser);
                TempData["ToastSuccess"] = "Profile photo updated successfully.";
                return RedirectToAction(nameof(UserProfile));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing profile photo.");
                TempData["ToastError"] = "An unexpected error occurred while changing the profile photo.";
                return RedirectToAction(nameof(ChangePhoto));
            }
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var result = await _userService.ChangePasswordAsync(model.CurrentPassword, model.NewPassword);
                if (result)
                {
                    TempData["ToastSuccess"] = "Your password has been changed successfully.";
                    return RedirectToAction(nameof(UserProfile));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid current password.");
                    TempData["ToastError"] = "Your current password was incorrect. Please try again.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while changing the password.");
                TempData["ToastError"] = "An unexpected error occurred. Please try again.";
            }

            return View(model);
        }
    }
}