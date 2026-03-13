using Microsoft.AspNetCore.Mvc;
using FIREBASEASPMVC.Services;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IAuthService _authService;

        public ProfileController(IAuthService authService)
        {
            _authService = authService;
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

            return View(userSession);
        }
    }
}