namespace FIREBASEASPMVC.Repositories
{
    using FIREBASEASPMVC.Interfaces;
    using FIREBASEASPMVC.Models;
    using Microsoft.Extensions.Configuration;
    using Google.Cloud.Firestore;

    public class LeaveBalanceRepository : ILeaveBalanceRepository
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly string _collectionName = "leaveAssignments";

        public LeaveBalanceRepository(IConfiguration configuration)
        {
            var projectId = configuration["Firestore:ProjectId"];
            _firestoreDb = FirestoreDb.Create(projectId);
        }

        public async Task<LeaveBalance?> GetByEmployeeIdAsync(string employeeId)
        {
            try
            {
                var collection = _firestoreDb.Collection(_collectionName);
                var query = collection.WhereEqualTo("EmployeeId", employeeId);
                var snapshot = await query.GetSnapshotAsync();

                if (snapshot.Documents.Count > 0)
                {
                    var document = snapshot.Documents[0];
                    var leaveBalance = document.ConvertTo<LeaveBalance>();
                    leaveBalance.Id = document.Id;
                    return leaveBalance;
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching leave balance for employee {employeeId}: {ex.Message}", ex);
            }
        }

        public async Task<List<LeaveBalance>> GetAllAsync()
        {
            try
            {
                var collection = _firestoreDb.Collection(_collectionName);
                var snapshot = await collection.GetSnapshotAsync();

                var leaveBalances = new List<LeaveBalance>();
                foreach (var document in snapshot.Documents)
                {
                    var leaveBalance = document.ConvertTo<LeaveBalance>();
                    leaveBalance.Id = document.Id;
                    leaveBalances.Add(leaveBalance);
                }

                return leaveBalances;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching leave balances: {ex.Message}", ex);
            }
        }

        public async Task<LeaveBalance> CreateOrUpdateAsync(LeaveBalance leaveBalance)
        {
            try
            {
                var collection = _firestoreDb.Collection(_collectionName);

                // Try to find existing balance for this employee
                var query = collection.WhereEqualTo("EmployeeId", leaveBalance.EmployeeId);
                var snapshot = await query.GetSnapshotAsync();

                if (snapshot.Documents.Count > 0)
                {
                    // Update existing
                    var document = snapshot.Documents[0];
                    leaveBalance.Id = document.Id;
                    leaveBalance.LastUpdated = Timestamp.FromDateTime(DateTime.UtcNow);
                    await document.Reference.SetAsync(leaveBalance, SetOptions.MergeAll);
                }
                else
                {
                    // Create new
                    leaveBalance.Id = leaveBalance.Id ?? Guid.NewGuid().ToString();
                    leaveBalance.LastUpdated = Timestamp.FromDateTime(DateTime.UtcNow);
                    var document = collection.Document(leaveBalance.Id);
                    await document.SetAsync(leaveBalance);
                }

                return leaveBalance;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating/updating leave balance: {ex.Message}", ex);
            }
        }

        public async Task<Dictionary<string, LeaveBalance>> GetBalancesForEmployeesAsync(List<string> employeeIds)
        {
            try
            {
                var collection = _firestoreDb.Collection(_collectionName);
                var snapshot = await collection.GetSnapshotAsync();

                var balances = new Dictionary<string, LeaveBalance>();
                foreach (var document in snapshot.Documents)
                {
                    var leaveBalance = document.ConvertTo<LeaveBalance>();
                    leaveBalance.Id = document.Id;

                    if (employeeIds.Contains(leaveBalance.EmployeeId))
                    {
                        balances[leaveBalance.EmployeeId] = leaveBalance;
                    }
                }

                return balances;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching balances for employees: {ex.Message}", ex);
            }
        }
    }
}