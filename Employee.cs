namespace FIREBASEASPMVC.Models
{
    using Google.Cloud.Firestore;
    using System;

    [FirestoreData]
    public class Employee
    {
        [FirestoreDocumentId]
        public string Id { get; set; }   // Firestore auto-generated document ID

        [FirestoreProperty]
        public string EmployeeID { get; set; }  // Custom Employee Identifier

        [FirestoreProperty]
        public string EmailAddress { get; set; }

        [FirestoreProperty]
        public string Role { get; set; }

        [FirestoreProperty]
        public string Department { get; set; }

        [FirestoreProperty]
        public DateTime? CreatedAt { get; set; }

        [FirestoreProperty]
        public string FirstName { get; set; }

        [FirestoreProperty]
        public string LastName { get; set; }

        [FirestoreProperty]
        public string Gender { get; set; }  // New Gender field: "Male" or "Female"
    }
}