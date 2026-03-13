namespace FIREBASEASPMVC.Models
{
    public class LeaveAnalytics
    {
        public int TotalLeaves { get; set; }
        public int ApprovedLeaves { get; set; }
        public int PendingLeaves { get; set; }
        public int RejectedLeaves { get; set; }
        public decimal ApprovalRate { get; set; }
        public List<LeaveTrend> MonthlyTrends { get; set; } = new List<LeaveTrend>();
        public List<DepartmentLeaveStats> DepartmentStats { get; set; } = new List<DepartmentLeaveStats>();
        public List<LeaveTypeStats> LeaveTypeStats { get; set; } = new List<LeaveTypeStats>();
        public List<EmployeeLeaveStats> TopEmployees { get; set; } = new List<EmployeeLeaveStats>();
    }

    public class LeaveTrend
    {
        public string Month { get; set; }
        public int Requested { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }
    }

    public class DepartmentLeaveStats
    {
        public string Department { get; set; }
        public int TotalLeaves { get; set; }
        public int Approved { get; set; }
        public int Pending { get; set; }
        public int Rejected { get; set; }
        public decimal ApprovalRate { get; set; }
    }

    public class LeaveTypeStats
    {
        public string LeaveType { get; set; }
        public int Count { get; set; }
        public decimal Percentage { get; set; }
    }

    public class EmployeeLeaveStats
    {
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public int TotalLeaves { get; set; }
        public int ApprovedLeaves { get; set; }
    }

    public class AnalyticsFilter
    {
        public int? Year { get; set; }
        public string Department { get; set; }
        public string LeaveType { get; set; }
        public string EmployeeId { get; set; }
    }
}