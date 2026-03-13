using FIREBASEASPMVC.Interfaces;
using Google.Cloud.Firestore;
using FIREBASEASPMVC.Models;
using FIREBASEASPMVC.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Repositories
{
    public class LeaveRepository : ILeaveRepository
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly ILeaveAssignmentService _leaveAssignmentService;
        private const string CollectionName = "leave_requests";

        public LeaveRepository(FirestoreService firestoreService, ILeaveAssignmentService leaveAssignmentService)
        {
            _firestoreDb = firestoreService.GetFirestoreDb();
            _leaveAssignmentService = leaveAssignmentService;
            Console.WriteLine("LeaveRepository initialized with balance service");
        }

        public async Task<string> CreateLeaveRequest(LeaveRequest leaveRequest)
        {
            try
            {
                Console.WriteLine($"Starting to create leave request for employee: {leaveRequest.EmployeeId}");

                leaveRequest.Id = Guid.NewGuid().ToString();
                leaveRequest.AppliedDate = DateTime.UtcNow;
                leaveRequest.UpdatedAt = DateTime.UtcNow;
                leaveRequest.Status = LeaveStatus.Pending;
                leaveRequest.SupervisorApproval = ApprovalStatus.Pending;
                leaveRequest.HODApproval = ApprovalStatus.Pending;
                leaveRequest.CurrentApprovalLevel = "supervisor";

                DocumentReference docRef = _firestoreDb.Collection(CollectionName).Document(leaveRequest.Id);
                await docRef.SetAsync(leaveRequest);

                Console.WriteLine($"Leave request created successfully with ID: {leaveRequest.Id}");
                return leaveRequest.Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR creating leave request: {ex.Message}");
                throw;
            }
        }

        public async Task<List<LeaveRequest>> GetAllLeaveRequests()
        {
            try
            {
                Console.WriteLine("Getting all leave requests...");

                Query leaveQuery = _firestoreDb.Collection(CollectionName);
                QuerySnapshot leaveQuerySnapshot = await leaveQuery.GetSnapshotAsync();

                List<LeaveRequest> leaveRequests = new List<LeaveRequest>();

                foreach (DocumentSnapshot documentSnapshot in leaveQuerySnapshot.Documents)
                {
                    if (documentSnapshot.Exists)
                    {
                        LeaveRequest leaveRequest = MapDocumentToLeaveRequest(documentSnapshot);
                        leaveRequests.Add(leaveRequest);
                    }
                }

                leaveRequests = leaveRequests.OrderByDescending(l => l.AppliedDate).ToList();
                Console.WriteLine($"Total leave requests found: {leaveRequests.Count}");
                return leaveRequests;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR getting leave requests: {ex.Message}");
                throw;
            }
        }

        public async Task<List<LeaveRequest>> GetLeaveRequestsByEmployeeId(string employeeId)
        {
            try
            {
                Console.WriteLine($"Getting leave requests for employee: {employeeId}");

                Query leaveQuery = _firestoreDb.Collection(CollectionName)
                    .WhereEqualTo("employeeId", employeeId);

                QuerySnapshot leaveQuerySnapshot = await leaveQuery.GetSnapshotAsync();

                List<LeaveRequest> leaveRequests = new List<LeaveRequest>();

                foreach (DocumentSnapshot documentSnapshot in leaveQuerySnapshot.Documents)
                {
                    if (documentSnapshot.Exists)
                    {
                        LeaveRequest leaveRequest = MapDocumentToLeaveRequest(documentSnapshot);
                        leaveRequests.Add(leaveRequest);
                    }
                }

                leaveRequests = leaveRequests.OrderByDescending(l => l.AppliedDate).ToList();
                return leaveRequests;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR getting employee leave requests: {ex.Message}");
                throw;
            }
        }

        public async Task<List<LeaveRequest>> GetPendingLeaveRequests()
        {
            try
            {
                Console.WriteLine("Getting pending leave requests...");

                Query leaveQuery = _firestoreDb.Collection(CollectionName)
                    .WhereEqualTo("status", LeaveStatus.Pending);

                QuerySnapshot leaveQuerySnapshot = await leaveQuery.GetSnapshotAsync();

                List<LeaveRequest> leaveRequests = new List<LeaveRequest>();

                foreach (DocumentSnapshot documentSnapshot in leaveQuerySnapshot.Documents)
                {
                    if (documentSnapshot.Exists)
                    {
                        LeaveRequest leaveRequest = MapDocumentToLeaveRequest(documentSnapshot);
                        leaveRequests.Add(leaveRequest);
                    }
                }

                leaveRequests = leaveRequests.OrderByDescending(l => l.AppliedDate).ToList();
                return leaveRequests;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR getting pending leave requests: {ex.Message}");
                throw;
            }
        }

        public async Task<LeaveRequest> GetLeaveRequestById(string id)
        {
            try
            {
                Console.WriteLine($"Getting leave request by ID: {id}");

                DocumentReference docRef = _firestoreDb.Collection(CollectionName).Document(id);
                DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();

                if (snapshot.Exists)
                {
                    return MapDocumentToLeaveRequest(snapshot);
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR getting leave request by ID: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateLeaveRequest(LeaveRequest leaveRequest)
        {
            try
            {
                Console.WriteLine($"Updating leave request: {leaveRequest.Id}");

                leaveRequest.UpdatedAt = DateTime.UtcNow;

                DocumentReference docRef = _firestoreDb.Collection(CollectionName).Document(leaveRequest.Id);
                await docRef.SetAsync(leaveRequest, SetOptions.Overwrite);

                Console.WriteLine($"Leave request {leaveRequest.Id} updated successfully");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR updating leave request: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteLeaveRequest(string id)
        {
            try
            {
                Console.WriteLine($"Deleting leave request with ID: {id}");

                DocumentReference docRef = _firestoreDb.Collection(CollectionName).Document(id);
                await docRef.DeleteAsync();

                Console.WriteLine($"Leave request {id} deleted successfully");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR deleting leave request: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ProcessLeaveApproval(LeaveApprovalRequest approvalRequest)
        {
            try
            {
                Console.WriteLine($"🚀 STARTING APPROVAL: {approvalRequest.LeaveRequestId}, Action: {approvalRequest.Action}, Role: {approvalRequest.UserRole}");

                var leaveRequest = await GetLeaveRequestById(approvalRequest.LeaveRequestId);
                if (leaveRequest == null)
                {
                    Console.WriteLine("❌ Leave request not found!");
                    return false;
                }

                var updates = new Dictionary<string, object>
                {
                    ["updatedAt"] = DateTime.UtcNow
                };

                if (approvalRequest.UserRole == "supervisor")
                {
                    Console.WriteLine("👨‍💼 Processing as SUPERVISOR");

                    if (approvalRequest.Action == "approve")
                    {
                        updates["supervisorApproval"] = "approved";
                        updates["supervisorComments"] = approvalRequest.Comments ?? "";
                        updates["supervisorApprovedBy"] = approvalRequest.ApprovedBy;
                        updates["supervisorActionDate"] = DateTime.UtcNow;
                        updates["currentApprovalLevel"] = "hod";
                        updates["status"] = "pending";
                        Console.WriteLine("✅ Supervisor APPROVED - Moving to HOD");
                    }
                    else if (approvalRequest.Action == "reject")
                    {
                        updates["supervisorApproval"] = "rejected";
                        updates["status"] = "rejected";
                        updates["supervisorComments"] = approvalRequest.Comments ?? "";
                        updates["supervisorApprovedBy"] = approvalRequest.ApprovedBy;
                        updates["supervisorActionDate"] = DateTime.UtcNow;
                        updates["currentApprovalLevel"] = "completed";
                        updates["rejectedBy"] = approvalRequest.ApprovedBy;
                        updates["rejectedDate"] = DateTime.UtcNow;
                        updates["rejectionReason"] = approvalRequest.Comments ?? "";
                        Console.WriteLine("❌ Supervisor REJECTED - Status set to REJECTED");

                        await ReturnLeaveBalance(leaveRequest);
                    }
                }
                else if (approvalRequest.UserRole == "hod")
                {
                    Console.WriteLine("👨‍💼 Processing as HOD");

                    if (approvalRequest.Action == "approve")
                    {
                        updates["hodApproval"] = "approved";
                        updates["hodComments"] = approvalRequest.Comments ?? "";
                        updates["hodApprovedBy"] = approvalRequest.ApprovedBy;
                        updates["hodActionDate"] = DateTime.UtcNow;
                        updates["currentApprovalLevel"] = "completed";
                        updates["status"] = "approved";
                        Console.WriteLine("✅ HOD APPROVED - Final approval granted");
                    }
                    else if (approvalRequest.Action == "reject")
                    {
                        updates["hodApproval"] = "rejected";
                        updates["status"] = "rejected";
                        updates["hodComments"] = approvalRequest.Comments ?? "";
                        updates["hodApprovedBy"] = approvalRequest.ApprovedBy;
                        updates["hodActionDate"] = DateTime.UtcNow;
                        updates["currentApprovalLevel"] = "completed";
                        updates["rejectedBy"] = approvalRequest.ApprovedBy;
                        updates["rejectedDate"] = DateTime.UtcNow;
                        updates["rejectionReason"] = approvalRequest.Comments ?? "";
                        Console.WriteLine("❌ HOD REJECTED - Status set to REJECTED");

                        await ReturnLeaveBalance(leaveRequest);
                    }
                }

                Console.WriteLine($"📝 Final updates: {string.Join(", ", updates.Select(kv => $"{kv.Key}={kv.Value}"))}");
                DocumentReference docRef = _firestoreDb.Collection(CollectionName).Document(leaveRequest.Id);
                await docRef.UpdateAsync(updates);

                Console.WriteLine("🎉 SUCCESS: Firestore updated!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 ERROR: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
                return false;
            }
        }
        private async Task ReturnLeaveBalance(LeaveRequest leaveRequest)
        {
            try
            {
                Console.WriteLine($"🔄 RESTORING BALANCE for {leaveRequest.EmployeeName}");
                Console.WriteLine($"👤 EmployeeId: {leaveRequest.EmployeeId}");
                Console.WriteLine($"📝 Leave Type: {leaveRequest.LeaveType}, Days: {leaveRequest.TotalDays}");

                // Skip unpaid leave (same as Flutter)
                if (leaveRequest.LeaveType?.ToLower() == "unpaid")
                {
                    Console.WriteLine("💰 Unpaid leave - no balance to return");
                    return;
                }

                var currentYear = DateTime.UtcNow.Year;

                // METHOD 1: Try by EmployeeId first (same as Flutter)
                var assignment = await _leaveAssignmentService.GetEmployeeAssignmentAsync(leaveRequest.EmployeeId, currentYear);

                if (assignment == null)
                {
                    Console.WriteLine($"❌ No assignment found by EmployeeId, trying Name/Department...");

                    // METHOD 2: Try by Name and Department (same as Flutter)
                    var allAssignments = await _leaveAssignmentService.GetAllAssignmentsAsync(currentYear);
                    assignment = allAssignments.FirstOrDefault(a =>
                        a.EmployeeName?.ToLower() == leaveRequest.EmployeeName?.ToLower() &&
                        a.Department?.ToLower() == leaveRequest.Department?.ToLower()
                    );

                    if (assignment == null)
                    {
                        // METHOD 3: Try by Name only (same as Flutter)
                        assignment = allAssignments.FirstOrDefault(a =>
                            a.EmployeeName?.ToLower() == leaveRequest.EmployeeName?.ToLower()
                        );

                        if (assignment == null)
                        {
                            Console.WriteLine($"❌❌❌ NO ASSIGNMENT FOUND for employee: {leaveRequest.EmployeeName}");
                            Console.WriteLine("📋 Available assignments:");
                            foreach (var assign in allAssignments.Take(5))
                            {
                                Console.WriteLine($"   - {assign.EmployeeId} : {assign.EmployeeName} : {assign.Department}");
                            }
                            return;
                        }
                        else
                        {
                            Console.WriteLine($"✅ Found assignment by NAME ONLY");
                            Console.WriteLine($"📋 Actual EmployeeId: {assignment.EmployeeId}, Department: {assignment.Department}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"✅ Found assignment by NAME/DEPARTMENT");
                    }
                }
                else
                {
                    Console.WriteLine($"✅ Found assignment by EMPLOYEE ID");
                }

                Console.WriteLine($"💰 FOUND ASSIGNMENT: {assignment.EmployeeName}");
                Console.WriteLine($"📊 Current balances - Annual: {assignment.Annual}, Sick: {assignment.Sick}, Casual: {assignment.Casual}");

                // Add days back (EXACT same logic as Flutter)
                var daysToReturn = leaveRequest.TotalDays;
                var leaveType = leaveRequest.LeaveType?.ToLower();

                // Store original values for logging
                var originalAnnual = assignment.Annual;
                var originalSick = assignment.Sick;
                var originalCasual = assignment.Casual;

                // Use EXACT field names from your Firestore (same as Flutter)
                switch (leaveType)
                {
                    case "annual":
                        assignment.Annual += daysToReturn;
                        Console.WriteLine($"✅ Added {daysToReturn} days to Annual: {originalAnnual} → {assignment.Annual}");
                        break;
                    case "sick":
                        assignment.Sick += daysToReturn;
                        Console.WriteLine($"✅ Added {daysToReturn} days to Sick: {originalSick} → {assignment.Sick}");
                        break;
                    case "casual":
                        assignment.Casual += daysToReturn;
                        Console.WriteLine($"✅ Added {daysToReturn} days to Casual: {originalCasual} → {assignment.Casual}");
                        break;
                    case "maternity":
                        assignment.Maternity += daysToReturn;
                        Console.WriteLine($"✅ Added {daysToReturn} days to Maternity: {assignment.Maternity}");
                        break;
                    case "paternity":
                        assignment.Paternity += daysToReturn;
                        Console.WriteLine($"✅ Added {daysToReturn} days to Paternity: {assignment.Paternity}");
                        break;
                    default:
                        Console.WriteLine($"⚠️ Unknown leave type: {leaveType}");
                        return;
                }

                // Update the assignment (same as Flutter)
                Console.WriteLine("💾 Saving assignment update...");
                var updatedAssignment = await _leaveAssignmentService.CreateOrUpdateAssignmentAsync(assignment);

                if (updatedAssignment != null)
                {
                    Console.WriteLine($"🎉 BALANCE RESTORED SUCCESSFULLY!");
                    Console.WriteLine($"📊 FINAL BALANCES - Annual: {updatedAssignment.Annual}, Sick: {updatedAssignment.Sick}, Casual: {updatedAssignment.Casual}");

                    // Update leave request to mark balance as restored
                    var balanceUpdates = new Dictionary<string, object>
                    {
                        ["balanceRestored"] = true,
                        ["balanceRestoredAt"] = DateTime.UtcNow,
                        ["balanceRestoredDays"] = daysToReturn
                    };

                    DocumentReference docRef = _firestoreDb.Collection(CollectionName).Document(leaveRequest.Id);
                    await docRef.UpdateAsync(balanceUpdates);
                }
                else
                {
                    Console.WriteLine($"❌ FAILED to update assignment");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 ERROR in ReturnLeaveBalance: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
            }
        }

        public async Task DebugEmployeeAssignment(string employeeId)
        {
            try
            {
                Console.WriteLine($"=== DEBUGGING ASSIGNMENT FOR EMPLOYEE: {employeeId} ===");

                var currentYear = DateTime.UtcNow.Year;
                var assignment = await _leaveAssignmentService.GetEmployeeAssignmentAsync(employeeId, currentYear);

                if (assignment != null)
                {
                    Console.WriteLine("Assignment found:");
                    Console.WriteLine($"  ID: {assignment.Id}");
                    Console.WriteLine($"  Employee: {assignment.EmployeeName}");
                    Console.WriteLine($"  Year: {assignment.Year}");
                    Console.WriteLine($"  Annual: {assignment.Annual}");
                    Console.WriteLine($"  Sick: {assignment.Sick}");
                    Console.WriteLine($"  Casual: {assignment.Casual}");
                    Console.WriteLine($"  Maternity: {assignment.Maternity}");
                    Console.WriteLine($"  Paternity: {assignment.Paternity}");
                }
                else
                {
                    Console.WriteLine("No assignment found for current year");

                    // Check all assignments
                    var allAssignments = await _leaveAssignmentService.GetAllAssignmentsAsync(currentYear);
                    var employeeAssignments = allAssignments.Where(a => a.EmployeeId == employeeId).ToList();

                    Console.WriteLine($"Found {employeeAssignments.Count} assignments for this employee:");
                    foreach (var assign in employeeAssignments)
                    {
                        Console.WriteLine($"  Year: {assign.Year}, Annual: {assign.Annual}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Debug error: {ex.Message}");
            }
        }

        public async Task DebugLeaveRequest(string id)
        {
            try
            {
                Console.WriteLine($"=== DEBUGGING LEAVE REQUEST {id} ===");

                DocumentReference docRef = _firestoreDb.Collection(CollectionName).Document(id);
                DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();

                if (snapshot.Exists)
                {
                    Console.WriteLine("Document exists! Here are ALL the fields:");
                    foreach (var field in snapshot.ToDictionary())
                    {
                        Console.WriteLine($"  {field.Key} = {field.Value}");
                    }
                }
                else
                {
                    Console.WriteLine("Document does NOT exist!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Debug error: {ex.Message}");
            }
        }

        public async Task<List<LeaveRequest>> GetLeaveRequestsByStatus(string status)
        {
            try
            {
                Console.WriteLine($"Getting leave requests with status: {status}");

                Query leaveQuery = _firestoreDb.Collection(CollectionName)
                    .WhereEqualTo("status", status);

                QuerySnapshot leaveQuerySnapshot = await leaveQuery.GetSnapshotAsync();

                List<LeaveRequest> leaveRequests = new List<LeaveRequest>();

                foreach (DocumentSnapshot documentSnapshot in leaveQuerySnapshot.Documents)
                {
                    if (documentSnapshot.Exists)
                    {
                        LeaveRequest leaveRequest = MapDocumentToLeaveRequest(documentSnapshot);
                        leaveRequests.Add(leaveRequest);
                    }
                }

                leaveRequests = leaveRequests.OrderByDescending(l => l.AppliedDate).ToList();
                return leaveRequests;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR getting leave requests by status: {ex.Message}");
                throw;
            }
        }

        public async Task<List<LeaveRequest>> GetLeaveRequestsBySupervisor(string supervisorName)
        {
            try
            {
                Console.WriteLine($"Getting leave requests for supervisor: {supervisorName}");

                Query leaveQuery = _firestoreDb.Collection(CollectionName)
                    .WhereEqualTo("supervisorApproval", ApprovalStatus.Pending);

                QuerySnapshot leaveQuerySnapshot = await leaveQuery.GetSnapshotAsync();

                List<LeaveRequest> leaveRequests = new List<LeaveRequest>();

                foreach (DocumentSnapshot documentSnapshot in leaveQuerySnapshot.Documents)
                {
                    if (documentSnapshot.Exists)
                    {
                        LeaveRequest leaveRequest = MapDocumentToLeaveRequest(documentSnapshot);
                        leaveRequests.Add(leaveRequest);
                    }
                }

                leaveRequests = leaveRequests.OrderByDescending(l => l.AppliedDate).ToList();
                return leaveRequests;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR getting supervisor leave requests: {ex.Message}");
                throw;
            }
        }

        private LeaveRequest MapDocumentToLeaveRequest(DocumentSnapshot document)
        {
            try
            {
                var leaveRequest = new LeaveRequest
                {
                    Id = document.Id
                };

                leaveRequest.EmployeeId = GetDocumentValue<string>(document, "employeeId");
                leaveRequest.EmployeeName = GetDocumentValue<string>(document, "employeeName");
                leaveRequest.Department = GetDocumentValue<string>(document, "department");
                leaveRequest.LeaveType = GetDocumentValue<string>(document, "leaveType");
                leaveRequest.Reason = GetDocumentValue<string>(document, "reason");
                leaveRequest.Status = GetDocumentValue<string>(document, "status") ?? LeaveStatus.Pending;
                leaveRequest.SupervisorApproval = GetDocumentValue<string>(document, "supervisorApproval") ?? ApprovalStatus.Pending;
                leaveRequest.SupervisorComments = GetDocumentValue<string>(document, "supervisorComments");
                leaveRequest.HODApproval = GetDocumentValue<string>(document, "hodApproval") ?? ApprovalStatus.Pending;
                leaveRequest.HODComments = GetDocumentValue<string>(document, "hodComments");
                leaveRequest.CurrentApprovalLevel = GetDocumentValue<string>(document, "currentApprovalLevel") ?? "supervisor";
                leaveRequest.SupervisorApprovedBy = GetDocumentValue<string>(document, "supervisorApprovedBy");
                leaveRequest.HODApprovedBy = GetDocumentValue<string>(document, "hodApprovedBy");
                leaveRequest.RejectedBy = GetDocumentValue<string>(document, "rejectedBy");
                leaveRequest.RejectionReason = GetDocumentValue<string>(document, "rejectionReason");
                leaveRequest.TotalDays = GetDocumentValue<int>(document, "totalDays");

                leaveRequest.AttachmentName = GetDocumentValue<string>(document, "attachmentName");
                leaveRequest.AttachmentPath = GetDocumentValue<string>(document, "attachmentPath");
                leaveRequest.AttachmentUrl = GetDocumentValue<string>(document, "attachmentUrl");
                leaveRequest.AttachmentSize = GetDocumentValue<string>(document, "attachmentSize");
                leaveRequest.AttachmentUploadCompleted = GetDocumentValue<bool?>(document, "attachmentUploadCompleted") ?? false;
                leaveRequest.AttachmentUploadError = GetDocumentValue<string>(document, "attachmentUploadError");

                leaveRequest.StartDate = GetDocumentTimestamp(document, "startDate");
                leaveRequest.EndDate = GetDocumentTimestamp(document, "endDate");
                leaveRequest.AppliedDate = GetDocumentTimestamp(document, "appliedDate");
                leaveRequest.UpdatedAt = GetDocumentTimestamp(document, "updatedAt");
                leaveRequest.RejectedDate = GetDocumentTimestamp(document, "rejectedDate");
                leaveRequest.AttachmentUploadedAt = GetDocumentTimestamp(document, "attachmentUploadedAt");
                leaveRequest.SupervisorActionDate = GetDocumentTimestamp(document, "supervisorActionDate");
                leaveRequest.HODActionDate = GetDocumentTimestamp(document, "hodActionDate");
                leaveRequest.BalanceRestoredAt = GetDocumentTimestamp(document, "balanceRestoredAt");

                leaveRequest.BackgroundProcessingCompleted = GetDocumentValue<bool?>(document, "backgroundProcessingCompleted") ?? false;
                leaveRequest.BalanceRestored = GetDocumentValue<bool?>(document, "balanceRestored") ?? false;
                leaveRequest.BalanceRestoredDays = GetDocumentValue<int>(document, "balanceRestoredDays");

                if (leaveRequest.AppliedDate == default)
                    leaveRequest.AppliedDate = DateTime.UtcNow;

                if (leaveRequest.UpdatedAt == default)
                    leaveRequest.UpdatedAt = DateTime.UtcNow;

                return leaveRequest;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR mapping document {document.Id} to leave request: {ex.Message}");
                return new LeaveRequest
                {
                    Id = document.Id,
                    EmployeeName = "Unknown Employee",
                    Status = LeaveStatus.Pending,
                    AppliedDate = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CurrentApprovalLevel = "supervisor"
                };
            }
        }

        private T GetDocumentValue<T>(DocumentSnapshot document, string fieldName)
        {
            try
            {
                if (document.ContainsField(fieldName))
                {
                    return document.GetValue<T>(fieldName);
                }
                return default(T);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not get field '{fieldName}' from document {document.Id}: {ex.Message}");
                return default(T);
            }
        }

        private DateTime GetDocumentTimestamp(DocumentSnapshot document, string fieldName)
        {
            try
            {
                if (document.ContainsField(fieldName))
                {
                    if (document.TryGetValue<Timestamp>(fieldName, out var timestamp))
                    {
                        return timestamp.ToDateTime();
                    }

                    var stringValue = GetDocumentValue<string>(document, fieldName);
                    if (!string.IsNullOrEmpty(stringValue) && DateTime.TryParse(stringValue, out var dateTime))
                    {
                        return dateTime;
                    }
                }
                return default;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not get timestamp field '{fieldName}' from document {document.Id}: {ex.Message}");
                return default;
            }
        }
    }
}