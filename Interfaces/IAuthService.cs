using FIREBASEASPMVC.Models;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Services
{
    public interface IAuthService
    {
        Task<UserSession> LoginAsync(string email, string password);
        Task<bool> LogoutAsync();
        Task<UserSession> GetCurrentUserAsync();
        Task<bool> DeleteUserAsync(string email);
        Task<bool> UpdateUserEmailAsync(string oldEmail, string newEmail);
        Task<bool> RefreshUserSessionAsync(string email);
        bool IsUserInRole(string role);
        bool IsAdmin();
        bool IsHOD();
        bool IsSupervisor();
        bool IsEmployee();
        bool IsHR();
        bool CanApproveLeaves();
        string GetUserDepartment();
        string GetUserId();
        string GetUserRole();
        string GetUserEmail();
    }
}