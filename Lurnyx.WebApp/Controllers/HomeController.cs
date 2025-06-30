using AutoMapper;
using Lurnyx.WebApp.Models.ViewModels;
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
            //Mock data
            var profileImage = "/img/default-profile.jpg"; 

            var userProfileImageUrl = ""; 

            if (!string.IsNullOrWhiteSpace(userProfileImageUrl))
            {
                profileImage = userProfileImageUrl;
            }

            var model = new UserProfileViewModel
            {
                FullName = $"{User.Identity.Name}",
                Email = "example@lurnyx.com",
                ContactNumber = "+63 912 345 6789",
                OrganizationName = "Alliance Software Inc.",
                ProfileImageUrl = profileImage,
                TrainingsRated = 24,
                TrainingsViewed = 156,
                AverageRatingGiven = 4.2,
                YearsAsMember = 2
            };

            return View(model);
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult EditProfileInfo()
        {
            var model = new UserProfileViewModel
            {
                FullName = $"{User.Identity.Name}",
                Email = "example@lurnyx.com",
                ContactNumber = "+63 912 345 6789",
                OrganizationName = "Alliance Software Inc.",
            };

            return View(model);
        }

        [Authorize(Roles = "SUPER_ADMIN,USER")]
        public IActionResult ChangePhoto()
        {
            var model = new UserProfileViewModel
            {
                ProfileImageUrl = "/img/default-profile.jpg"
            };

            return View(model);
        }
    }
}