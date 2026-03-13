using Microsoft.AspNetCore.Mvc;
using FIREBASEASPMVC.Models;
using FIREBASEASPMVC.Services;
using System;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Controllers
{
    public class AnalyticsController : Controller
    {
        private readonly IAnalyticsService _analyticsService;
        private readonly IAuthService _authService;
        private readonly ILogger<AnalyticsController> _logger;

        public AnalyticsController(
            IAnalyticsService analyticsService,
            IAuthService authService,
            ILogger<AnalyticsController> logger)
        {
            _analyticsService = analyticsService;
            _authService = authService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userSession = await _authService.GetCurrentUserAsync();
            if (userSession?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            // Set ViewData for layout sidebar
            ViewData["UserFirstName"] = userSession.FirstName;
            ViewData["UserLastName"] = userSession.LastName;
            ViewData["UserDisplayName"] = userSession.DisplayName;
            ViewData["UserRole"] = userSession.Role;
            ViewData["UserDepartment"] = userSession.Department;
            ViewData["UserInitials"] = userSession.Initials;

            // Check if user has access to analytics (Admin, HR, HOD, Supervisor)
            if (!_authService.IsAdmin() && !_authService.IsHR() && !_authService.IsHOD() && !_authService.IsSupervisor())
            {
                TempData["Error"] = "You don't have permission to access analytics.";
                return RedirectToAction("Index", "Home");
            }

            try
            {
                var filter = new AnalyticsFilter { Year = DateTime.Now.Year };
                var analytics = await _analyticsService.GetLeaveAnalyticsAsync(filter);

                ViewBag.Years = GetAvailableYears();
                ViewBag.CurrentYear = DateTime.Now.Year;
                ViewBag.UserRole = _authService.GetUserRole();
                ViewBag.UserDepartment = _authService.GetUserDepartment();

                return View(analytics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading analytics data");
                TempData["Error"] = "Error loading analytics data. Please try again.";
                return View(new LeaveAnalytics());
            }
        }

        [HttpPost]
        public async Task<IActionResult> Index(AnalyticsFilter filter)
        {
            var userSession = await _authService.GetCurrentUserAsync();
            if (userSession?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            // Set ViewData for layout sidebar
            ViewData["UserFirstName"] = userSession.FirstName;
            ViewData["UserLastName"] = userSession.LastName;
            ViewData["UserDisplayName"] = userSession.DisplayName;
            ViewData["UserRole"] = userSession.Role;
            ViewData["UserDepartment"] = userSession.Department;
            ViewData["UserInitials"] = userSession.Initials;

            try
            {
                var analytics = await _analyticsService.GetLeaveAnalyticsAsync(filter);

                ViewBag.Years = GetAvailableYears();
                ViewBag.CurrentYear = filter.Year ?? DateTime.Now.Year;
                ViewBag.UserRole = _authService.GetUserRole();
                ViewBag.UserDepartment = _authService.GetUserDepartment();
                ViewBag.Filter = filter;

                return View(analytics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading filtered analytics data");
                TempData["Error"] = "Error loading analytics data. Please try again.";
                return View(new LeaveAnalytics());
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartmentStats()
        {
            try
            {
                var stats = await _analyticsService.GetDepartmentStatsAsync();
                return Json(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting department stats");
                return Json(new { error = "Error loading department statistics" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMonthlyTrends(int year)
        {
            try
            {
                var trends = await _analyticsService.GetMonthlyTrendsAsync(year);
                return Json(trends);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting monthly trends");
                return Json(new { error = "Error loading monthly trends" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetLeaveTypeDistribution()
        {
            try
            {
                var distribution = await _analyticsService.GetLeaveTypeDistributionAsync();
                return Json(distribution);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting leave type distribution");
                return Json(new { error = "Error loading leave type distribution" });
            }
        }

        private List<int> GetAvailableYears()
        {
            var currentYear = DateTime.Now.Year;
            return Enumerable.Range(currentYear - 2, 5).ToList(); // Last 2 years + next 2 years
        }
    }
}