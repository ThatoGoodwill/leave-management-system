namespace FIREBASEASPMVC.Models
{

    using Google.Cloud.Firestore;


        [FirestoreData]
        public class LeaveBalance
        {
            [FirestoreProperty]
            public string Id { get; set; } = string.Empty;

            [FirestoreProperty]
            public string EmployeeId { get; set; } = string.Empty;

            [FirestoreProperty]
            public string EmployeeName { get; set; } = string.Empty;

            [FirestoreProperty]
            public string Department { get; set; } = string.Empty;

            [FirestoreProperty]
            public int Year { get; set; } = DateTime.Now.Year;

            // Leave balances
            [FirestoreProperty]
            public int Annual { get; set; }

            [FirestoreProperty]
            public int Sick { get; set; }

            [FirestoreProperty]
            public int Casual { get; set; }

            [FirestoreProperty]
            public int Maternity { get; set; }

            [FirestoreProperty]
            public int Paternity { get; set; }

            [FirestoreProperty]
            public int Unpaid { get; set; }

            [FirestoreProperty]
            public string AssignedBy { get; set; } = "System";

            [FirestoreProperty]
            public Timestamp AssignedDate { get; set; } = Timestamp.FromDateTime(DateTime.UtcNow);

            [FirestoreProperty]
            public Timestamp LastUpdated { get; set; } = Timestamp.FromDateTime(DateTime.UtcNow);
        }
    }

