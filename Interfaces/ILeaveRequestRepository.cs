namespace FIREBASEASPMVC.Interfaces
{
    using FIREBASEASPMVC.Models;
   

    
        public interface ILeaveRequestRepository
        {
            Task<List<LeaveRequest>> GetAllAsync();
            Task<LeaveRequest?> GetByIdAsync(string id);
            Task<List<LeaveRequest>> GetByEmployeeIdAsync(string employeeId);
            Task<LeaveRequest> CreateAsync(LeaveRequest leaveRequest);
            Task<LeaveRequest?> UpdateAsync(string id, LeaveRequest leaveRequest);
            Task<bool> DeleteAsync(string id);
            Task<List<LeaveRequest>> GetByStatusAsync(string status);
            Task<List<LeaveRequest>> GetByDepartmentAsync(string department);
        }
    
}
