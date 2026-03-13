using FIREBASEASPMVC.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Interfaces
{
    public interface ILeaveRepository
    {
        Task<string> CreateLeaveRequest(LeaveRequest leaveRequest);
        Task<List<LeaveRequest>> GetAllLeaveRequests();
        Task<List<LeaveRequest>> GetLeaveRequestsByEmployeeId(string employeeId);
        Task<List<LeaveRequest>> GetPendingLeaveRequests();
        Task<LeaveRequest> GetLeaveRequestById(string id);
        Task<bool> UpdateLeaveRequest(LeaveRequest leaveRequest);
        Task<bool> DeleteLeaveRequest(string id);
        Task<bool> ProcessLeaveApproval(LeaveApprovalRequest approvalRequest);
        Task<List<LeaveRequest>> GetLeaveRequestsByStatus(string status);
        Task<List<LeaveRequest>> GetLeaveRequestsBySupervisor(string supervisorName);
        public async Task DebugLeaveRequest(string id) { }

    }
}