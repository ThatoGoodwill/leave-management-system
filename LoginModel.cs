using System.ComponentModel.DataAnnotations;

namespace FIREBASEASPMVC.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Invalid email address format")]
        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }

    public class UserSession
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string DisplayName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Role { get; set; }
        public string Department { get; set; }
        public bool IsAuthenticated { get; set; }
        public DateTime LoginTime { get; set; }
        public bool IsAdmin { get; set; } 
        // Helper properties
        public string RoleBadgeClass => Role?.ToLower() switch
        {
            "admin" => "bg-danger",
            "hod" => "bg-warning",
            "supervisor" => "bg-info",
            "hr" => "bg-success",
            _ => "bg-secondary"
        };

        public string Initials => GetInitials();

        private string GetInitials()
        {
            if (string.IsNullOrEmpty(DisplayName)) return "U";
            var names = DisplayName.Split(' ');
            if (names.Length >= 2)
                return $"{names[0][0]}{names[1][0]}".ToUpper();
            return names[0][0].ToString().ToUpper();
        }
    }
}
