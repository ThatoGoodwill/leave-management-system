using Microsoft.AspNetCore.Mvc;
using FIREBASEASPMVC.Models;
using FIREBASEASPMVC.Interfaces;
using FIREBASEASPMVC.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Controllers
{
    public class TeamCalendarController : Controller
    {
        private readonly ILeaveRepository _leaveRepository;
        private readonly IAuthService _authService;
        private readonly ILeaveFilterService _leaveFilterService;

        public TeamCalendarController(
            ILeaveRepository leaveRepository,
            IAuthService authService,
            ILeaveFilterService leaveFilterService)
        {
            _leaveRepository = leaveRepository;
            _authService = authService;
            _leaveFilterService = leaveFilterService;
        }

        // GET: TeamCalendar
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
                var filteredLeaves = await _leaveFilterService.GetFilteredLeavesAsync();
                return View(filteredLeaves);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading team calendar: {ex.Message}";
                return View(new List<LeaveRequest>());
            }
        }
    }
}