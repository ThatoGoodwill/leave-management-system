using FIREBASEASPMVC.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Services
{
    public interface ITeamCalendarService
    {
        Task<List<LeaveRequest>> GetLeaveRequestsByDepartment(string department);
        Task<List<LeaveRequest>> GetLeaveRequestsByDateAndDepartment(DateTime date, string department);
        Task<Employee> GetCurrentUserAsync(string userId);
        Task<Dictionary<string, int>> GetLeaveStatistics(string department);
    }
}