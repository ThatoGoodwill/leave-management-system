namespace FIREBASEASPMVC.Models
{
    public static class RoleConstants
    {
        public const string Admin = "Admin";
        public const string HOD = "HOD";
        public const string Supervisor = "Supervisor";
        public const string Employee = "Employee";
        public const string HR = "HR";

        public static readonly string[] AllRoles = { Admin, HOD, Supervisor, Employee, HR };

        public static readonly string[] ManagementRoles = { Admin, HOD, Supervisor, HR };
        public static readonly string[] ApprovalRoles = { HOD, Supervisor };
    }

    public static class RoleExtensions
    {
        public static bool IsAdmin(this string role) => role == RoleConstants.Admin;
        public static bool IsHOD(this string role) => role == RoleConstants.HOD;
        public static bool IsSupervisor(this string role) => role == RoleConstants.Supervisor;
        public static bool IsEmployee(this string role) => role == RoleConstants.Employee;
        public static bool IsHR(this string role) => role == RoleConstants.HR;

        public static bool CanApproveLeaves(this string role) => RoleConstants.ApprovalRoles.Contains(role);
        public static bool IsManagement(this string role) => RoleConstants.ManagementRoles.Contains(role);
    }
}