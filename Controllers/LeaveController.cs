using Microsoft.AspNetCore.Mvc;
using FIREBASEASPMVC.Models;
using FIREBASEASPMVC.Interfaces;
using FIREBASEASPMVC.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Controllers
{
    public class LeaveController : Controller
    {
        private readonly ILeaveRepository _leaveRepository;
        private readonly IAuthService _authService;
        private readonly ILeaveFilterService _leaveFilterService;

        public LeaveController(
            ILeaveRepository leaveRepository,
            IAuthService authService,
            ILeaveFilterService leaveFilterService)
        {
            _leaveRepository = leaveRepository;
            _authService = authService;
            _leaveFilterService = leaveFilterService;
        }

        // GET: Leave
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

                // Set permissions for UI
                foreach (var leave in filteredLeaves)
                {
                    leave.CanApprove = _leaveFilterService.CanApproveLeave(leave);
                    leave.CanReject = _leaveFilterService.CanApproveLeave(leave);
                }

                // Set user role for the view
                ViewData["UserRole"] = _authService.GetUserRole()?.ToLower() ?? "supervisor";

                return View(filteredLeaves);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading leave requests: {ex.Message}";
                return View(new List<LeaveRequest>());
            }
        }

        // GET: Leave/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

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
                var leaveRequest = await _leaveRepository.GetLeaveRequestById(id);
                if (leaveRequest == null)
                {
                    return NotFound();
                }

                // Check if user can view this leave
                if (!_leaveFilterService.CanViewLeave(leaveRequest))
                {
                    TempData["Error"] = "You don't have permission to view this leave request.";
                    return RedirectToAction("Index");
                }

                // Set permissions for UI
                leaveRequest.CanApprove = _leaveFilterService.CanApproveLeave(leaveRequest);
                leaveRequest.CanReject = _leaveFilterService.CanApproveLeave(leaveRequest);

                // Set user role for the view
                ViewData["UserRole"] = _authService.GetUserRole()?.ToLower() ?? "supervisor";

                return View(leaveRequest);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading leave details: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Leave/Approve
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(string id, string comments, string role)
        {
            try
            {
                var leaveRequest = await _leaveRepository.GetLeaveRequestById(id);
                if (leaveRequest == null)
                {
                    TempData["Error"] = "Leave request not found";
                    return RedirectToAction("Index");
                }

                // Check permission
                if (!_leaveFilterService.CanApproveLeave(leaveRequest))
                {
                    TempData["Error"] = "You don't have permission to approve this leave request";
                    return RedirectToAction("Index");
                }

                var userSession = await _authService.GetCurrentUserAsync();
                var userRole = _authService.GetUserRole();

                var approvalRequest = new LeaveApprovalRequest
                {
                    LeaveRequestId = id,
                    Action = "approve",
                    Comments = comments,
                    ApprovedBy = userSession.DisplayName,
                    UserRole = userRole.ToLower()
                };

                var result = await _leaveRepository.ProcessLeaveApproval(approvalRequest);

                if (result)
                {
                    TempData["Success"] = "Leave request approved successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to approve leave request.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error approving leave: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // Add this temporary action to debug a specific leave request
        public async Task<IActionResult> Debug(string id)
        {
            await _leaveRepository.DebugLeaveRequest(id);
            TempData["Success"] = "Check console for debug output";
            return RedirectToAction("Index");
        }

        // POST: Leave/Reject
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(string id, string comments, string role)
        {
            try
            {
                var leaveRequest = await _leaveRepository.GetLeaveRequestById(id);
                if (leaveRequest == null)
                {
                    TempData["Error"] = "Leave request not found";
                    return RedirectToAction("Index");
                }

                // Check permission
                if (!_leaveFilterService.CanApproveLeave(leaveRequest))
                {
                    TempData["Error"] = "You don't have permission to reject this leave request";
                    return RedirectToAction("Index");
                }

                if (string.IsNullOrEmpty(comments))
                {
                    TempData["Error"] = "Rejection reason is required";
                    return RedirectToAction("Index");
                }

                var userSession = await _authService.GetCurrentUserAsync();
                var userRole = _authService.GetUserRole();

                var approvalRequest = new LeaveApprovalRequest
                {
                    LeaveRequestId = id,
                    Action = "reject",
                    Comments = comments,
                    ApprovedBy = userSession.DisplayName,
                    UserRole = userRole.ToLower()
                };

                var result = await _leaveRepository.ProcessLeaveApproval(approvalRequest);

                if (result)
                {
                    TempData["Success"] = "Leave request rejected successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to reject leave request.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error rejecting leave: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Create()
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

            return View();
        }

        public async Task<IActionResult> MyLeaves()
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
                var myLeaves = filteredLeaves.Where(l => l.EmployeeId == _authService.GetUserId()).ToList();
                return View(myLeaves);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading your leaves: {ex.Message}";
                return View(new List<LeaveRequest>());
            }
        }

        public async Task<IActionResult> Pending()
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

            if (!_authService.CanApproveLeaves())
            {
                TempData["Error"] = "You don't have permission to view pending leaves for approval.";
                return RedirectToAction("Index");
            }

            try
            {
                var leavesForApproval = await _leaveFilterService.GetLeavesForApprovalAsync();
                return View(leavesForApproval);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading pending leaves: {ex.Message}";
                return View(new List<LeaveRequest>());
            }
        }

        public async Task<IActionResult> Download(string id)
        {
            try
            {
                var leaveRequest = await _leaveRepository.GetLeaveRequestById(id);
                if (leaveRequest == null)
                {
                    TempData["Error"] = "Leave request not found.";
                    return RedirectToAction("Index");
                }

                if (!_leaveFilterService.CanViewLeave(leaveRequest))
                {
                    TempData["Error"] = "You don't have permission to download this attachment.";
                    return RedirectToAction("Index");
                }

                if (string.IsNullOrEmpty(leaveRequest.AttachmentUrl))
                {
                    TempData["Error"] = "No attachment found for this leave request.";
                    return RedirectToAction("Details", new { id });
                }

                if (leaveRequest.AttachmentUrl.StartsWith("http"))
                {
                    return Redirect(leaveRequest.AttachmentUrl);
                }

                if (!string.IsNullOrEmpty(leaveRequest.AttachmentPath) && System.IO.File.Exists(leaveRequest.AttachmentPath))
                {
                    var memory = new MemoryStream();
                    using (var stream = new FileStream(leaveRequest.AttachmentPath, FileMode.Open))
                    {
                        await stream.CopyToAsync(memory);
                    }
                    memory.Position = 0;

                    var contentType = GetContentType(leaveRequest.AttachmentPath);
                    return File(memory, contentType, leaveRequest.AttachmentName);
                }

                TempData["Error"] = "Attachment file not found or inaccessible.";
                return RedirectToAction("Details", new { id });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error downloading attachment: {ex.Message}";
                return RedirectToAction("Details", new { id });
            }
        }

        private string GetContentType(string path)
        {
            var types = new Dictionary<string, string>
            {
                { ".pdf", "application/pdf" },
                { ".jpg", "image/jpeg" },
                { ".jpeg", "image/jpeg" },
                { ".png", "image/png" },
                { ".doc", "application/msword" },
                { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
                { ".txt", "text/plain" }
            };

            var ext = Path.GetExtension(path).ToLowerInvariant();
            return types.ContainsKey(ext) ? types[ext] : "application/octet-stream";
        }
    }
}