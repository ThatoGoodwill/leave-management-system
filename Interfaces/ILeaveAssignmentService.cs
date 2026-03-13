using FIREBASEASPMVC.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Interfaces
{
    public interface ILeaveAssignmentService
    {
        // Policy Management
        Task<List<LeavePolicy>> GetAllPoliciesAsync();
        Task<LeavePolicy> GetPolicyByIdAsync(string id);
        Task<LeavePolicy> CreatePolicyAsync(LeavePolicy policy);
        Task<LeavePolicy> UpdatePolicyAsync(LeavePolicy policy);
        Task<bool> DeletePolicyAsync(string id);
        Task<LeavePolicy> GetActivePolicyAsync();

        // Assignment Operations
        Task<List<EmployeeLeaveAssignment>> GetAllAssignmentsAsync(int year);
        Task<EmployeeLeaveAssignment> GetEmployeeAssignmentAsync(string employeeId, int year);
        Task<EmployeeLeaveAssignment> CreateOrUpdateAssignmentAsync(EmployeeLeaveAssignment assignment);
        Task<bool> DeleteAssignmentAsync(string assignmentId);
        Task<List<EmployeeLeaveAssignment>> GetAssignmentsByDepartmentAsync(string department, int year);
        Task<bool> BulkUpdateAssignmentsAsync(List<EmployeeLeaveAssignment> assignments);

        // Policy Application
        Task<bool> ApplyPolicyToAllEmployeesAsync(string policyId, int year);
        Task<bool> ApplyActivePolicyToAllEmployeesAsync(int year);
        Task<int> GetAssignedEmployeesCountAsync(int year);
    }
}