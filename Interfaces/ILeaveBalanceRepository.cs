namespace FIREBASEASPMVC.Interfaces
{
    using FIREBASEASPMVC.Models;



    public interface ILeaveBalanceRepository
    {
        Task<LeaveBalance?> GetByEmployeeIdAsync(string employeeId);
        Task<List<LeaveBalance>> GetAllAsync();
        Task<LeaveBalance> CreateOrUpdateAsync(LeaveBalance leaveBalance);
        Task<Dictionary<string, LeaveBalance>> GetBalancesForEmployeesAsync(List<string> employeeIds);
    }
}
