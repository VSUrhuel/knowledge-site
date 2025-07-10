using AutoMapper;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.Interfaces.Users;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lurnyx.WebApp.Controllers.Users
{
    [Authorize(Roles = "SUPER_ADMIN,USER")]
    [Route("User/[controller]/[action]")]
    public class DashboardController : ControllerBase<DashboardController>
    {
        private readonly IUserDashboardService _userDashboardService;

        public DashboardController(
                            IHttpContextAccessor httpContextAccessor,
                            ILoggerFactory loggerFactory,
                            IConfiguration configuration,
                            IUserDashboardService userDashboardService,
                            IMapper mapper = null)
            : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _userDashboardService = userDashboardService ?? throw new ArgumentNullException(nameof(userDashboardService));
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // 1. Fetch dynamic data from the service
                var dashboardData = await _userDashboardService.GetDashboardDataAsync();

                // 2. Map the service DTO to the ViewModel the view expects
                var model = _mapper.Map<DashboardDto>(dashboardData);

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching dashboard data for current user.");
                TempData["ToastError"] = "Could not load your dashboard. Please try again later.";

                // Initialize the model with empty, non-null properties to prevent view errors
                var emptyModel = new DashboardDto
                {
                    Stats = new(),
                    RecentActivities = new(),
                    Progress = new(),
                    SuggestedTrainings = new()
                };
                return View(emptyModel);
            }
        }
    }
}
