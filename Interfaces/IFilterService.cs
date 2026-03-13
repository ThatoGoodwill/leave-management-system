using FIREBASEASPMVC.Interfaces;
using FIREBASEASPMVC.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Services
{
    public interface ILeaveFilterService
    {
        Task<List<LeaveRequest>> GetFilteredLeavesAsync();
        Task<List<LeaveRequest>> GetLeavesForApprovalAsync();
        bool CanViewLeave(LeaveRequest leave);
        bool CanApproveLeave(LeaveRequest leave);
    }

    public class LeaveFilterService : ILeaveFilterService
    {
        private readonly IAuthService _authService;
        private readonly ILeaveRepository _leaveRepository;

        public LeaveFilterService(IAuthService authService, ILeaveRepository leaveRepository)
        {
            _authService = authService;
            _leaveRepository = leaveRepository;
        }

        public async Task<List<LeaveRequest>> GetFilteredLeavesAsync()
        {
            var allLeaves = await _leaveRepository.GetAllLeaveRequests();

            // Filter based on role and department
            if (_authService.IsAdmin() || _authService.IsHR())
            {
                // Admin and HR can see all leaves
                return allLeaves;
            }
            else if (_authService.IsHOD())
            {
                // HOD can see leaves from their department only
                var userDepartment = _authService.GetUserDepartment();
                return allLeaves.Where(l => l.Department == userDepartment).ToList();
            }
            else if (_authService.IsSupervisor())
            {
                // Supervisor can see leaves from their department only
                var userDepartment = _authService.GetUserDepartment();
                return allLeaves.Where(l => l.Department == userDepartment).ToList();
            }
            else
            {
                // Regular employees can only see their own leaves
                var userId = _authService.GetUserId();
                return allLeaves.Where(l => l.EmployeeId == userId).ToList();
            }
        }

        public async Task<List<LeaveRequest>> GetLeavesForApprovalAsync()
        {
            var allLeaves = await _leaveRepository.GetAllLeaveRequests();
            var pendingLeaves = allLeaves.Where(l => l.Status == "pending").ToList();

            if (_authService.IsAdmin() || _authService.IsHR())
            {
                // Admin and HR can approve all pending leaves
                return pendingLeaves;
            }
            else if (_authService.IsHOD())
            {
                // HOD can approve leaves from their department that are at HOD level
                var userDepartment = _authService.GetUserDepartment();
                return pendingLeaves.Where(l =>
                    l.Department == userDepartment &&
                    l.CurrentApprovalLevel == "hod" // UPDATED: Only show leaves at HOD level
                ).ToList();
            }
            else if (_authService.IsSupervisor())
            {
                // Supervisor can approve leaves from their department that are at supervisor level
                var userDepartment = _authService.GetUserDepartment();
                return pendingLeaves.Where(l =>
                    l.Department == userDepartment &&
                    l.CurrentApprovalLevel == "supervisor" // UPDATED: Only show leaves at supervisor level
                ).ToList();
            }
            else
            {
                // Regular employees have no leaves to approve
                return new List<LeaveRequest>();
            }
        }

        public bool CanViewLeave(LeaveRequest leave)
        {
            if (_authService.IsAdmin() || _authService.IsHR())
                return true;

            if (_authService.IsHOD() || _authService.IsSupervisor())
                return leave.Department == _authService.GetUserDepartment();

            // Employees can only view their own leaves
            return leave.EmployeeId == _authService.GetUserId();
        }

        public bool CanApproveLeave(LeaveRequest leave)
        {
            if (leave.Status != "pending") return false;

            if (_authService.IsAdmin() || _authService.IsHR())
                return true;

            if (_authService.IsHOD() && leave.Department == _authService.GetUserDepartment())
                return leave.CurrentApprovalLevel == "hod"; // UPDATED: Check approval level

            if (_authService.IsSupervisor() && leave.Department == _authService.GetUserDepartment())
                return leave.CurrentApprovalLevel == "supervisor"; // UPDATED: Check approval level

            return false;
        }
    }
}