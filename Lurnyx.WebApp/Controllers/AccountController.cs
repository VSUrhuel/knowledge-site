using Lurnyx.Data.Models;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.Manager;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Authentication;
using Lurnyx.WebApp.Models;
using Lurnyx.WebApp.Mvc;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.WebApp.Controllers
{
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
        /// <param name="localizer">The localizer.</param>
        /// <param name="userService">The user service.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="loggerFactory">The logger factory.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="mapper">The mapper.</param>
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
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public IActionResult Register(UserViewModel model)
        {
            try
            {
                _userService.RegisterUser(model);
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
            return View();
        }

        #endregion

        #region Login / Logout

        /// <summary>
        /// Login Method
        /// </summary>
        /// <returns>Created response view</returns>
        [HttpGet]
        [AllowAnonymous]
        public ActionResult Login()
        {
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
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl)
        {
            this._session.SetString("HasSession", "Exist");

            // Fake user login
            // User user = new() { Id = 0, UserId = "0", Name = "Name", Password = "Password" };
            
            // await this._signInManager.SignInAsync(user);
            // this._session.SetString("UserName", model.UserId);
            // return RedirectToAction("Index", "Home");
            // return View();


            // This variable will hold the user from the database if authentication is successful.
            User user = null;

            var loginResult = _userService.AuthenticateUser(model.Email, model.Password, ref user);
            if (loginResult == LoginResult.Success)
            {
                await this._signInManager.SignInAsync(user);
                this._session.SetString("UserId", user.Id.ToString());
                this._session.SetString("UserFirstName", user.FirstName);
                this._session.SetString("UserLastName", user.LastName);
                this._session.SetString("UserRole", user.Role.ToString());
                // All Users will be redirected to Home/Dashboard
                return RedirectToAction("Dashboard", "Home"); 
            }
            else
            {
                TempData["ErrorMessage"] = "Incorrect Email or Password";
                return View();
            }
        }

        /// <summary>
        /// Sign Out current account and return login view.
        /// </summary>
        /// <returns>Created response view</returns>
        [AllowAnonymous]
        public async Task<IActionResult> SignOutUser()
        {
            await this._signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        #endregion

        #region Password Reset

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var token = _userService.GeneratePasswordResetToken(model.Email);

                if (token != null)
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
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                TempData["ErrorMessage"] = "A valid token is required to reset your password.";
                return RedirectToAction("Login");
            }

            var model = new ResetPasswordViewModel { Token = token };
            return View(model); 
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = _userService.ResetPassword(model.Token, model.Password);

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
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }
        
        // This can be removed or repurposed for an authenticated user changing their own password.
        // [HttpGet]
        // [AllowAnonymous]
        // public IActionResult ChangePassword()
        // {
        //     return View();
        // }

        #endregion
    }
}
