using Google.Cloud.Firestore;

namespace FIREBASEASPMVC.Models
{
    [FirestoreData]
    public class Admin
    {
        [FirestoreProperty]
        public string Id { get; set; }

        [FirestoreProperty]
        public string Email { get; set; }


        [FirestoreProperty]
        public string DisplayName { get; set; }

        [FirestoreProperty]
        public string Role { get; set; } = "Admin";

        [FirestoreProperty]
        public bool IsActive { get; set; } = true;

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime? LastLogin { get; set; }
    }
}