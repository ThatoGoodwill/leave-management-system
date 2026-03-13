using FIREBASEASPMVC.Models;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Services
{
    public interface IUserRegistrationService
    {
        Task<bool> RegisterEmployeeInAuthAsync(Employee employee, string password);
        Task<bool> EnsureUserExistsInAuthAsync(string email, string password);
        Task<bool> UpdateUserPasswordAsync(string email, string newPassword);
    }
}