namespace FIREBASEASPMVC.Models
{
   
        public class LeaveRequestWithBalance
        {
            public LeaveRequest LeaveRequest { get; set; } = new();
            public LeaveBalance? LeaveBalance { get; set; }
            public int RemainingBalance { get; set; }
        }
    
}
