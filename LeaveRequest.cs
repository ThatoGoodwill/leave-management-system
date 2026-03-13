using System;
using Google.Cloud.Firestore;

namespace FIREBASEASPMVC.Models
{
    [FirestoreData]
    public class LeaveRequest
    {
        [FirestoreProperty]
        public string Id { get; set; }

        [FirestoreProperty]
        public string EmployeeId { get; set; }

        [FirestoreProperty]
        public string EmployeeName { get; set; }

        [FirestoreProperty]
        public string Department { get; set; }

        [FirestoreProperty]
        public string LeaveType { get; set; }

        [FirestoreProperty]
        public DateTime StartDate { get; set; }

        [FirestoreProperty]
        public DateTime EndDate { get; set; }

        [FirestoreProperty]
        public int TotalDays { get; set; }

        [FirestoreProperty]
        public string Reason { get; set; }

        [FirestoreProperty]
        public string Status { get; set; } = "pending";

        [FirestoreProperty]
        public string SupervisorApproval { get; set; } = "pending";

        [FirestoreProperty]
        public string SupervisorComments { get; set; }

        [FirestoreProperty]
        public string HODApproval { get; set; } = "pending";

        [FirestoreProperty]
        public string HODComments { get; set; }

        // ADDED: Multi-level approval properties
        [FirestoreProperty]
        public string CurrentApprovalLevel { get; set; } = "supervisor";

        [FirestoreProperty]
        public string SupervisorApprovedBy { get; set; }

        [FirestoreProperty]
        public DateTime? SupervisorActionDate { get; set; }

        [FirestoreProperty]
        public string HODApprovedBy { get; set; }

        [FirestoreProperty]
        public DateTime? HODActionDate { get; set; }

        [FirestoreProperty]
        public string AttachmentName { get; set; }

        [FirestoreProperty]
        public string AttachmentPath { get; set; }

        [FirestoreProperty]
        public string AttachmentUrl { get; set; }

        [FirestoreProperty]
        public string AttachmentSize { get; set; }

        [FirestoreProperty]
        public bool AttachmentUploadCompleted { get; set; }

        [FirestoreProperty]
        public string AttachmentUploadError { get; set; }

        [FirestoreProperty]
        public DateTime AttachmentUploadedAt { get; set; }

        [FirestoreProperty]
        public DateTime AppliedDate { get; set; }

        [FirestoreProperty]
        public DateTime UpdatedAt { get; set; }

        [FirestoreProperty]
        public bool BackgroundProcessingCompleted { get; set; }

        [FirestoreProperty]
        public string BackgroundProcessingError { get; set; }

        [FirestoreProperty]
        public bool BalanceRestored { get; set; }

        [FirestoreProperty]
        public DateTime BalanceRestoredAt { get; set; }

        [FirestoreProperty]
        public int BalanceRestoredDays { get; set; }

        [FirestoreProperty]
        public string RejectedBy { get; set; }

        [FirestoreProperty]
        public DateTime RejectedDate { get; set; }

        [FirestoreProperty]
        public string RejectionReason { get; set; }

        // Helper properties for UI
        public bool CanApprove { get; set; }
        public bool CanReject { get; set; }
        public bool HasAttachment => !string.IsNullOrEmpty(AttachmentUrl);
    }

    public class LeaveApprovalRequest
    {
        public string LeaveRequestId { get; set; }
        public string Comments { get; set; }
        public string Action { get; set; }
        public string ApprovedBy { get; set; }
        public string UserRole { get; set; }
    }

    public static class LeaveStatus
    {
        public const string Pending = "pending";
        public const string Approved = "approved";
        public const string Rejected = "rejected";
    }

    public static class ApprovalStatus
    {
        public const string Pending = "pending";
        public const string Approved = "approved";
        public const string Rejected = "rejected";
    }

    public static class LeaveTypes
    {
        public const string Annual = "Annual";
        public const string Sick = "Sick";
        public const string Maternity = "Maternity";
        public const string Paternity = "Paternity";
        public const string Compassionate = "Compassionate";
        public const string Study = "Study";
        public const string Unpaid = "Unpaid";
    }
}