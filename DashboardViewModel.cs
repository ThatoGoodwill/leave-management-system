namespace FIREBASEASPMVC.Models
{
    public class DashboardViewModel
    {
        public int TotalLeaveRequests { get; set; }
        public int ApprovedLeaves { get; set; }
        public int PendingRequests { get; set; }
        public int RejectedLeaves { get; set; }
        public decimal ApprovalRate { get; set; }
        public decimal RejectionRate { get; set; }
        public decimal MonthlyGrowth { get; set; }
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public int UpcomingLeaves { get; set; }
        public string AverageApprovalTime { get; set; }
        public List<DepartmentStat> DepartmentStats { get; set; }
        public List<Activity> RecentActivities { get; set; }
    }

    public class DepartmentStat
    {
        public string DepartmentName { get; set; }
        public int TotalRequests { get; set; }
        public int Approved { get; set; }
        public int Pending { get; set; }
        public int Rejected { get; set; }
        public decimal ApprovalRate { get; set; }
        public string Trend { get; set; } // "up", "down", "stable"
    }

    public class Activity
    {
        public string Type { get; set; } // "success", "warning", "info", "error"
        public string Icon { get; set; }
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }
        public string Status { get; set; } // "success", "pending", "rejected"
    }
}
