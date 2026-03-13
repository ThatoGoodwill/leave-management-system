using Google.Cloud.Firestore;
using System.ComponentModel.DataAnnotations;

namespace FIREBASEASPMVC.Models
{
    [FirestoreData]
    public class EmployeeLeaveAssignment
    {
        [FirestoreDocumentId]
        public string Id { get; set; }

        [FirestoreProperty]
        [Required]
        public string EmployeeId { get; set; }

        [FirestoreProperty]
        public string EmployeeName { get; set; }

        [FirestoreProperty]
        public string Department { get; set; }

        [FirestoreProperty]
        [Required]
        [Range(0, 365, ErrorMessage = "Annual leave must be between 0 and 365 days")]
        public int Annual { get; set; } = 0;

        [FirestoreProperty]
        [Required]
        [Range(0, 365, ErrorMessage = "Sick leave must be between 0 and 365 days")]
        public int Sick { get; set; } = 0;

        [FirestoreProperty]
        [Required]
        [Range(0, 365, ErrorMessage = "Casual leave must be between 0 and 365 days")]
        public int Casual { get; set; } = 0;

        [FirestoreProperty]
        [Required]
        [Range(0, 365, ErrorMessage = "Maternity leave must be between 0 and 365 days")]
        public int Maternity { get; set; } = 0;

        [FirestoreProperty]
        [Required]
        [Range(0, 365, ErrorMessage = "Paternity leave must be between 0 and 365 days")]
        public int Paternity { get; set; } = 0;

        [FirestoreProperty]
        [Required]
        [Range(0, 365, ErrorMessage = "Unpaid leave must be between 0 and 365 days")]
        public int Unpaid { get; set; } = 0;

        [FirestoreProperty]
        public int Year { get; set; } = DateTime.Now.Year;

        [FirestoreProperty]
        public Timestamp AssignedDate { get; set; }

        [FirestoreProperty]
        public string AssignedBy { get; set; }

        [FirestoreProperty]
        public Timestamp LastUpdated { get; set; }
    }
}