// Models/LeavePolicyViewModel.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FIREBASEASPMVC.Models
{
    public class LeavePolicyViewModel
    {
        public List<LeaveTypeAssignment> CurrentAssignments { get; set; }
        public QuickSetModel QuickSetModel { get; set; }
    }

    public class LeaveTypeAssignment
    {
        public string LeaveType { get; set; }
        public int AssignedDays { get; set; }
        public string Accrual { get; set; }
        public bool CarryOver { get; set; }
        public string ColorClass { get; set; }
        public string FirebaseKey { get; set; }
    }

    public class QuickSetModel
    {
        [Required]
        [Range(0, 365, ErrorMessage = "Days must be between 0 and 365")]
        public int AnnualDays { get; set; }

        [Required]
        [Range(0, 365, ErrorMessage = "Days must be between 0 and 365")]
        public int SickDays { get; set; }

        [Required]
        [Range(0, 365, ErrorMessage = "Days must be between 0 and 365")]
        public int CasualDays { get; set; }

        [Required]
        [Range(0, 365, ErrorMessage = "Days must be between 0 and 365")]
        public int MaternityDays { get; set; }

        [Required]
        [Range(0, 365, ErrorMessage = "Days must be between 0 and 365")]
        public int PaternityDays { get; set; }

        [Required]
        [Range(0, 365, ErrorMessage = "Days must be between 0 and 365")]
        public int UnpaidDays { get; set; }
    }

    public class EmployeeLeaveBalance
    {
        public int AnnualLeave { get; set; }
        public int SickLeave { get; set; }
        public int CasualLeave { get; set; }
        public int MaternityLeave { get; set; }
        public int PaternityLeave { get; set; }
        public int UnpaidLeave { get; set; }
    }
}