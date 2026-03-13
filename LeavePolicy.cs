using Google.Cloud.Firestore;
using System.ComponentModel.DataAnnotations;

namespace FIREBASEASPMVC.Models
{
    [FirestoreData]
    public class LeavePolicy
    {
        [FirestoreDocumentId]
        public string Id { get; set; }

        [FirestoreProperty]
        [Required(ErrorMessage = "Policy name is required")]
        public string PolicyName { get; set; }

        [FirestoreProperty]
        public string Description { get; set; }

        [FirestoreProperty]
        [Required]
        [Range(0, 365, ErrorMessage = "Annual leave must be between 0 and 365 days")]
        public int AnnualLeaveDays { get; set; } = 21;

        [FirestoreProperty]
        [Required]
        [Range(0, 365, ErrorMessage = "Sick leave must be between 0 and 365 days")]
        public int SickLeaveDays { get; set; } = 14;

        [FirestoreProperty]
        [Required]
        [Range(0, 365, ErrorMessage = "Casual leave must be between 0 and 365 days")]
        public int CasualLeaveDays { get; set; } = 7;

        [FirestoreProperty]
        [Required]
        [Range(0, 365, ErrorMessage = "Maternity leave must be between 0 and 365 days")]
        public int MaternityLeaveDays { get; set; } = 90;

        [FirestoreProperty]
        [Required]
        [Range(0, 365, ErrorMessage = "Paternity leave must be between 0 and 365 days")]
        public int PaternityLeaveDays { get; set; } = 14;

        [FirestoreProperty]
        [Required]
        [Range(0, 365, ErrorMessage = "Unpaid leave must be between 0 and 365 days")]
        public int UnpaidLeaveDays { get; set; } = 30;

        [FirestoreProperty]
        public bool IsActive { get; set; } = true;

        [FirestoreProperty]
        public Timestamp CreatedDate { get; set; }

        [FirestoreProperty]
        public Timestamp UpdatedDate { get; set; }

        [FirestoreProperty]
        public string CreatedBy { get; set; }
    }
}