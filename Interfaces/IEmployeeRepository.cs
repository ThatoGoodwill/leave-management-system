using FIREBASEASPMVC.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<bool> UpdateEmployee(Employee employee);
        Task<List<Employee>> GetAllEmployees();
        Task<Employee> GetEmployeeById(string id);
        Task<string> AddEmployee(Employee employee);
        Task<bool> DeleteEmployee(string id);
        Task<Employee> GetEmployeeByEmployeeId(string employeeId);
    }
}