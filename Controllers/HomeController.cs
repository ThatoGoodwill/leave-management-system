using Microsoft.AspNetCore.Mvc;
using FIREBASEASPMVC.Services;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAuthService _authService;
        private readonly ILeaveFilterService _leaveFilterService;

        public HomeController(
            ILogger<HomeController> logger,
            IAuthService authService,
            ILeaveFilterService leaveFilterService)
        {
            _logger = logger;
            _authService = authService;
            _leaveFilterService = leaveFilterService;
        }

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

            try
            {
                // Get role-filtered data
                var filteredLeaves = await _leaveFilterService.GetFilteredLeavesAsync();
                var leavesForApproval = await _leaveFilterService.GetLeavesForApprovalAsync();

                // For employees, get their own leaves count
                var myLeavesCount = filteredLeaves.Count(l => l.EmployeeId == _authService.GetUserId());

                ViewBag.TotalLeaves = filteredLeaves.Count;
                ViewBag.MyLeaves = myLeavesCount;
                ViewBag.PendingApproval = leavesForApproval.Count;
                ViewBag.UserSession = userSession;
                ViewBag.CanApprove = _authService.CanApproveLeaves();
                ViewBag.UserRole = _authService.GetUserRole();
                ViewBag.UserDepartment = _authService.GetUserDepartment();

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard data");

                // Set default values
                ViewBag.TotalLeaves = 0;
                ViewBag.MyLeaves = 0;
                ViewBag.PendingApproval = 0;
                ViewBag.UserSession = userSession;
                ViewBag.CanApprove = false;
                ViewBag.UserRole = _authService.GetUserRole();
                ViewBag.UserDepartment = _authService.GetUserDepartment();

                TempData["Warning"] = "Some data couldn't be loaded. Please try again.";
                return View();
            }
        }
        [HttpGet]
        public async Task<IActionResult> TestAuth(string email = "test@leavepulse.com", string password = "test123")
        {
            try
            {
                var authService = HttpContext.RequestServices.GetService<IAuthService>();
                var firestoreService = HttpContext.RequestServices.GetService<FirestoreService>();

                // Check Firestore
                var employee = await firestoreService.GetEmployeeByEmailAsync(email);
                var admin = await firestoreService.GetAdminByEmailAsync(email);

                return Json(new
                {
                    FirestoreEmployee = employee != null ? new { employee.FirstName, employee.LastName, employee.Role } : null,
                    FirestoreAdmin = admin != null ? new { admin.Email, admin.Role } : null,
                    Message = "Use this to verify user exists in Firestore before testing login"
                });
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

     }
}