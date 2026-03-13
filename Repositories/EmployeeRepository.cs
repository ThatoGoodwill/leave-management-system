using FIREBASEASPMVC.Models;
using FIREBASEASPMVC.Services;
using FIREBASEASPMVC.Interfaces;
using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly IAuthService _authService;
        private const string CollectionName = "employees";

        public EmployeeRepository(FirestoreService firestoreService, IAuthService authService)
        {
            _firestoreDb = firestoreService.GetFirestoreDb();
            _authService = authService;
            Console.WriteLine("EmployeeRepository initialized");
        }

        public async Task<bool> UpdateEmployee(Employee employee)
        {
            try
            {
                Console.WriteLine($"=== UPDATING EMPLOYEE: {employee.Id} ===");
                Console.WriteLine($"📝 New Role: {employee.Role}");
                Console.WriteLine($"📝 New Department: {employee.Department}");
                Console.WriteLine($"📝 Email: {employee.EmailAddress}");

                if (string.IsNullOrEmpty(employee.Id))
                {
                    throw new ArgumentException("Employee Id is required for update");
                }

                // Get the current employee data to check if role/department changed
                var currentEmployee = await GetEmployeeById(employee.Id);
                if (currentEmployee == null)
                {
                    throw new Exception($"Employee with ID {employee.Id} not found");
                }

                bool roleChanged = currentEmployee.Role != employee.Role;
                bool departmentChanged = currentEmployee.Department != employee.Department;

                Console.WriteLine($"🔄 Changes detected - Role: {roleChanged}, Department: {departmentChanged}");
                Console.WriteLine($"📊 Before - Role: {currentEmployee.Role}, Department: {currentEmployee.Department}");
                Console.WriteLine($"📊 After - Role: {employee.Role}, Department: {employee.Department}");

                // Create update dictionary
                var updates = new Dictionary<string, object>
                {
                    { "FirstName", employee.FirstName },
                    { "LastName", employee.LastName },
                    { "EmailAddress", employee.EmailAddress },
                    { "Role", employee.Role },
                    { "Department", employee.Department }
                };

                Console.WriteLine($"📋 Update fields: {string.Join(", ", updates.Keys)}");

                // Update Firestore
                DocumentReference docRef = _firestoreDb.Collection(CollectionName).Document(employee.Id);
                await docRef.UpdateAsync(updates);

                // Verify the update
                var updatedDoc = await docRef.GetSnapshotAsync();
                if (updatedDoc.Exists)
                {
                    var updatedEmployee = updatedDoc.ConvertTo<Employee>();
                    Console.WriteLine($"✅ VERIFIED UPDATE:");
                    Console.WriteLine($"   - Role: {updatedEmployee.Role}");
                    Console.WriteLine($"   - Department: {updatedEmployee.Department}");
                    Console.WriteLine($"   - Email: {updatedEmployee.EmailAddress}");
                    Console.WriteLine($"   - Name: {updatedEmployee.FirstName} {updatedEmployee.LastName}");

                    // CRITICAL: Refresh session if the updated user is currently logged in
                    if ((roleChanged || departmentChanged) && !string.IsNullOrEmpty(employee.EmailAddress))
                    {
                        Console.WriteLine($"🔄 Attempting to refresh session for: {employee.EmailAddress}");

                        var currentUserSession = await _authService.GetCurrentUserAsync();
                        if (currentUserSession != null && currentUserSession.Email == employee.EmailAddress)
                        {
                            Console.WriteLine($"🎯 User {employee.EmailAddress} is currently logged in - refreshing session");
                            bool refreshSuccess = await _authService.RefreshUserSessionAsync(employee.EmailAddress);

                            if (refreshSuccess)
                            {
                                Console.WriteLine($"✅ Session refreshed successfully for {employee.EmailAddress}");
                                Console.WriteLine($"🔄 User role changed from {currentEmployee.Role} to {employee.Role}");
                                Console.WriteLine($"🔄 User department changed from {currentEmployee.Department} to {employee.Department}");
                            }
                            else
                            {
                                Console.WriteLine($"❌ Failed to refresh session for {employee.EmailAddress}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"ℹ️ User {employee.EmailAddress} is not currently logged in - no session refresh needed");
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"❌ ERROR: Document not found after update");
                }

                Console.WriteLine($"✅ Employee {employee.FirstName} {employee.LastName} updated successfully");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR updating employee: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        public async Task<List<Employee>> GetAllEmployees()
        {
            try
            {
                Query employeeQuery = _firestoreDb.Collection(CollectionName);
                QuerySnapshot employeeQuerySnapshot = await employeeQuery.GetSnapshotAsync();

                List<Employee> employees = new List<Employee>();

                foreach (DocumentSnapshot documentSnapshot in employeeQuerySnapshot.Documents)
                {
                    if (documentSnapshot.Exists)
                    {
                        Employee employee = documentSnapshot.ConvertTo<Employee>();
                        employee.Id = documentSnapshot.Id;
                        employees.Add(employee);
                    }
                }

                Console.WriteLine($"✅ Retrieved {employees.Count} employees");
                return employees;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR getting employees: {ex.Message}");
                throw;
            }
        }

        public async Task<Employee> GetEmployeeById(string id)
        {
            try
            {
                DocumentReference docRef = _firestoreDb.Collection(CollectionName).Document(id);
                DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();

                if (snapshot.Exists)
                {
                    Employee employee = snapshot.ConvertTo<Employee>();
                    employee.Id = snapshot.Id;
                    return employee;
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR getting employee by ID: {ex.Message}");
                throw;
            }
        }

        public async Task<string> AddEmployee(Employee employee)
        {
            try
            {
                if (string.IsNullOrEmpty(employee.Id))
                {
                    employee.Id = Guid.NewGuid().ToString();
                }

                if (string.IsNullOrEmpty(employee.EmployeeID))
                {
                    employee.EmployeeID = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
                }

                employee.CreatedAt = DateTime.UtcNow;

                DocumentReference docRef = _firestoreDb.Collection(CollectionName).Document(employee.Id);
                await docRef.SetAsync(employee);

                Console.WriteLine($"✅ Employee added: {employee.FirstName} {employee.LastName} ({employee.Role})");
                return employee.Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR adding employee: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteEmployee(string id)
        {
            try
            {
                DocumentReference docRef = _firestoreDb.Collection(CollectionName).Document(id);
                await docRef.DeleteAsync();
                Console.WriteLine($"✅ Employee deleted: {id}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR deleting employee: {ex.Message}");
                return false;
            }
        }

        public async Task<Employee> GetEmployeeByEmployeeId(string employeeId)
        {
            try
            {
                Query query = _firestoreDb.Collection(CollectionName)
                    .WhereEqualTo("EmployeeID", employeeId);
                QuerySnapshot querySnapshot = await query.GetSnapshotAsync();

                if (querySnapshot.Count > 0)
                {
                    var employee = querySnapshot.Documents[0].ConvertTo<Employee>();
                    employee.Id = querySnapshot.Documents[0].Id;
                    return employee;
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR getting employee by EmployeeID: {ex.Message}");
                throw;
            }
        }
    }
}