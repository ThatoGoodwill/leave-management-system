using System;
using System.Collections.Generic;

namespace FIREBASEASPMVC.Models
{
    public class TeamCalendarViewModel
    {
        public DateTime CurrentMonth { get; set; } = DateTime.Now;
        public List<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
        public string StatusFilter { get; set; } = "all";
        public string TypeFilter { get; set; } = "all";
        public string Department { get; set; }
        public int TotalLeaves { get; set; }
        public int PendingLeaves { get; set; }
        public int ApprovedLeaves { get; set; }
        public int RejectedLeaves { get; set; }
        public Employee CurrentUser { get; set; }
    }
}