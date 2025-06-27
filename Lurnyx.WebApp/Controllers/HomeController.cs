using AutoMapper;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lurnyx.WebApp.Controllers
{
    public class HomeController : ControllerBase<HomeController>
    {
        public HomeController(IHttpContextAccessor httpContextAccessor,
                             ILoggerFactory loggerFactory,
                             IConfiguration configuration,
                             IMapper mapper = null)
            : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
        }

        // Public landing page (future use)
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        // Protected Views (Require Login)
        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult Dashboard()
        {
            return View();
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult BrowseTrainings()
        {
            return View();
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult Training()
        {
            return View();
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult TrainingMaterials()
        {
            return View();
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult Ratings()
        {
            return View();
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult EditRatings()
        {
            return View();
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult UserProfile()
        {
            return View();
        }
    }
}