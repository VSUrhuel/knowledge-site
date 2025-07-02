using AutoMapper;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.Manager;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Authentication;
using Lurnyx.WebApp.Models;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.WebApp.Controllers
{
    [AllowAnonymous]
    public class AccountController : ControllerBase<AccountController>
    {
        private readonly SessionManager _sessionManager;
        private readonly SignInManager _signInManager;
        private readonly TokenValidationParametersFactory _tokenValidationParametersFactory;
        private readonly TokenProviderOptionsFactory _tokenProviderOptionsFactory;
        private readonly IConfiguration _appConfiguration;
        private readonly IUserService _userService;
        private readonly IEmailService _emailService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountController"/> class.
        /// </summary>
        /// <param name="signInManager">The sign in manager.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="loggerFactory">The logger factory.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="userService">The user service.</param>
        /// <param name="emailService">The email service.</param>
        /// <param name="tokenValidationParametersFactory">The token validation parameters factory.</param>
        /// <param name="tokenProviderOptionsFactory">The token provider options factory.</param>
        public AccountController(
                            SignInManager signInManager,
                            IHttpContextAccessor httpContextAccessor,
                            ILoggerFactory loggerFactory,
                            IConfiguration configuration,
                            IMapper mapper,
                            IUserService userService,
                            IEmailService emailService,
                            TokenValidationParametersFactory tokenValidationParametersFactory,
                            TokenProviderOptionsFactory tokenProviderOptionsFactory) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            this._sessionManager = new SessionManager(this._session);
            this._signInManager = signInManager;
            this._tokenProviderOptionsFactory = tokenProviderOptionsFactory;
            this._tokenValidationParametersFactory = tokenValidationParametersFactory;
            this._appConfiguration = configuration;
            this._userService = userService;
            this._emailService = emailService;
        }

        #region Registration
        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.LoginView = false; //To ensure hidden Header in View/Account/Components
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(UserViewModel model)
        {
            ViewBag.LoginView = false;
            try
            {
                await _userService.RegisterUserAsync(model);
                return RedirectToAction("Login", "Account");
            }
            catch(InvalidDataException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch(Exception ex)
            {
                this._logger.LogError(ex, ex.Message);
                TempData["ErrorMessage"] = Resources.Messages.Errors.ServerError;
            }
            return View(model);
        }

        #endregion

        #region Login / Logout

        /// <summary>
        /// Login Method
        /// </summary>
        /// <returns>Created response view</returns>
        [HttpGet]
        public ActionResult Login()
        {
            ViewBag.LoginView = false;
            TempData["returnUrl"] = System.Net.WebUtility.UrlDecode(HttpContext.Request.Query["ReturnUrl"]);
            this._sessionManager.Clear();
            this._session.SetString("SessionId", System.Guid.NewGuid().ToString());
            return this.View();
        }

        /// <summary>
        /// Authenticate user and signs the user in when successful.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="returnUrl">The return URL.</param>
        /// <returns> Created response view </returns>
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl)
        {
            ViewBag.LoginView = false;
            this._session.SetString("HasSession", "Exist");

            var user = await _userService.AuthenticateUserAsync(model.Email, model.Password);

            if (user != null)
            {
                await this._signInManager.SignInAsync(user);
                this._session.SetString("UserId", user.Id.ToString());
                this._session.SetString("UserFirstName", user.FirstName);
                this._session.SetString("UserLastName", user.LastName);
                this._session.SetString("UserRole", user.Role.ToString());

                // Redirect based on user role
                if (user.Role == UserRole.ADMIN)
                {
                    // Redirect to the Admin area's dashboard.
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }
                else
                {
                    // All other roles (SUPER_ADMIN, USER) go to the main user dashboard.
                    return RedirectToAction("Dashboard", "Home");
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Incorrect Email or Password";
                return View(model);
            }
        }


        /// <summary>
        /// Sign Out current account and return login view.
        /// </summary>
        /// <returns>Created response view</returns>
        public async Task<IActionResult> SignOutUser()
        {
            await this._signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        #endregion

        #region Password Reset

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            ViewBag.LoginView = false;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            ViewBag.LoginView = false;
            if (ModelState.IsValid)
            {
                var token = await _userService.GeneratePasswordResetTokenAsync(model.Email);

                if (!string.IsNullOrEmpty(token))
                {
                    var resetLink = Url.Action("ResetPassword", "Account", new { token }, Request.Scheme);
                    var subject = "Reset Your Lurnyx Password";
                    var message = $"Please reset your password by clicking this link: <a href='{resetLink}'>Reset Password</a>. This link will expire in one hour.";

                    await _emailService.SendEmailAsync(model.Email, subject, message);
                }

                // To prevent email enumeration, always show a generic confirmation message.
                return View("ForgotPasswordConfirmation");
            }

            return View(model);
        }
        
        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            ViewBag.LoginView = false;
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword(string token)
        {
            ViewBag.LoginView = false;
            if (string.IsNullOrWhiteSpace(token))
            {
                TempData["ErrorMessage"] = "A valid token is required to reset your password.";
                return RedirectToAction("Login");
            }

            var model = new ResetPasswordViewModel { Token = token };
            return View(model); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            ViewBag.LoginView = false;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _userService.ResetPasswordAsync(model.Token, model.Password);

            if (result)
            {
                return RedirectToAction("ResetPasswordConfirmation");
            }
            else
            {
                // Add a model error if the token is invalid or expired
                ModelState.AddModelError(string.Empty, "This password reset link is invalid or has expired. Please try again.");
                return View(model);
            }
        }
        
        [HttpGet]
        public IActionResult ResetPasswordConfirmation()
        {
            ViewBag.LoginView = false;
            return View();
        }
        
        #endregion
    }
}
