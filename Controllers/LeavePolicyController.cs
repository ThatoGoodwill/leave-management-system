// Controllers/LeavePolicyController.cs
using Microsoft.AspNetCore.Mvc;
using FIREBASEASPMVC.Models;
using FIREBASEASPMVC.Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace FIREBASEASPMVC.Controllers
{
    public class LeavePolicyController : Controller
    {
        private readonly FirestoreService _firestoreService;

        public LeavePolicyController(FirestoreService firestoreService)
        {
            _firestoreService = firestoreService;
        }

        // GET: LeavePolicy - Show current assigned days
        public async Task<IActionResult> Index()
        {
            try
            {
                // Get real current assignments from Firestore
                var currentAssignments = await GetCurrentAssignmentsFromFirestore();

                // Create QuickSetModel with CURRENT values from Firestore
                var quickSetModel = new QuickSetModel
                {
                    AnnualDays = GetAssignedDays(currentAssignments, "Annual Leave"),
                    SickDays = GetAssignedDays(currentAssignments, "Sick Leave"),
                    CasualDays = GetAssignedDays(currentAssignments, "Casual Leave"),
                    MaternityDays = GetAssignedDays(currentAssignments, "Maternity Leave"),
                    PaternityDays = GetAssignedDays(currentAssignments, "Paternity Leave"),
                    UnpaidDays = GetAssignedDays(currentAssignments, "Unpaid Leave")
                };

                var viewModel = new LeavePolicyViewModel
                {
                    CurrentAssignments = currentAssignments,
                    QuickSetModel = quickSetModel
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading leave policies: {ex.Message}";
                Console.WriteLine($"Error in Index: {ex}");
                return View(new LeavePolicyViewModel
                {
                    CurrentAssignments = new List<LeaveTypeAssignment>(),
                    QuickSetModel = new QuickSetModel()
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyQuickSet(QuickSetModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // 1. Update leave assignments in Firestore
                    await UpdateLeaveAssignmentsInFirestore(model);

                    // 2. Update ALL employees' leave balances
                    await UpdateAllEmployeesLeaveBalances(model);

                    TempData["SuccessMessage"] = "Leave days successfully applied to all employees!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Failed to apply leave days: {ex.Message}";
                    Console.WriteLine($"Error in ApplyQuickSet: {ex}");
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please correct the validation errors below.";
            }

            // If we got this far, something failed; redisplay form with current data
            try
            {
                var currentAssignments = await GetCurrentAssignmentsFromFirestore();
                var viewModel = new LeavePolicyViewModel
                {
                    CurrentAssignments = currentAssignments,
                    QuickSetModel = model
                };

                return View("Index", viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error reloading page: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Helper method to get assigned days for a specific leave type
        private int GetAssignedDays(List<LeaveTypeAssignment> assignments, string leaveType)
        {
            var assignment = assignments.Find(a => a.LeaveType == leaveType);
            return assignment?.AssignedDays ?? 0;
        }

        // Get current assignments from Firestore leaveAssignments collection
        private async Task<List<LeaveTypeAssignment>> GetCurrentAssignmentsFromFirestore()
        {
            try
            {
                // Get current leave days from employee assignments
                var leaveDays = await _firestoreService.GetCurrentLeaveDaysAsync();
                var assignments = new List<LeaveTypeAssignment>();

                // Create assignments from the leave days data
                var assignmentDefinitions = new[]
                {
                    new { Key = "annualLeave", Name = "Annual Leave", Accrual = "Monthly", CarryOver = true, Color = "primary" },
                    new { Key = "sickLeave", Name = "Sick Leave", Accrual = "Yearly", CarryOver = false, Color = "success" },
                    new { Key = "casualLeave", Name = "Casual Leave", Accrual = "Yearly", CarryOver = false, Color = "warning" },
                    new { Key = "maternityLeave", Name = "Maternity Leave", Accrual = "As needed", CarryOver = false, Color = "info" },
                    new { Key = "paternityLeave", Name = "Paternity Leave", Accrual = "As needed", CarryOver = false, Color = "secondary" },
                    new { Key = "unpaidLeave", Name = "Unpaid Leave", Accrual = "As needed", CarryOver = false, Color = "dark" }
                };

                foreach (var definition in assignmentDefinitions)
                {
                    var assignment = new LeaveTypeAssignment
                    {
                        FirebaseKey = definition.Key,
                        LeaveType = definition.Name,
                        AssignedDays = leaveDays.ContainsKey(definition.Key) ? leaveDays[definition.Key] : 0,
                        Accrual = definition.Accrual,
                        CarryOver = definition.CarryOver,
                        ColorClass = definition.Color
                    };

                    assignments.Add(assignment);
                }

                return assignments;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetCurrentAssignmentsFromFirestore: {ex}");
                // Return default assignments if Firestore is not accessible
                return await CreateDefaultAssignments();
            }
        }

        private async Task<List<LeaveTypeAssignment>> CreateDefaultAssignments()
        {
            // Create default assignments
            var defaultAssignments = new List<LeaveTypeAssignment>
            {
                new LeaveTypeAssignment { LeaveType = "Annual Leave", AssignedDays = 21, Accrual = "Monthly", CarryOver = true, ColorClass = "primary", FirebaseKey = "annualLeave" },
                new LeaveTypeAssignment { LeaveType = "Sick Leave", AssignedDays = 14, Accrual = "Yearly", CarryOver = false, ColorClass = "success", FirebaseKey = "sickLeave" },
                new LeaveTypeAssignment { LeaveType = "Casual Leave", AssignedDays = 7, Accrual = "Yearly", CarryOver = false, ColorClass = "warning", FirebaseKey = "casualLeave" },
                new LeaveTypeAssignment { LeaveType = "Maternity Leave", AssignedDays = 90, Accrual = "As needed", CarryOver = false, ColorClass = "info", FirebaseKey = "maternityLeave" },
                new LeaveTypeAssignment { LeaveType = "Paternity Leave", AssignedDays = 14, Accrual = "As needed", CarryOver = false, ColorClass = "secondary", FirebaseKey = "paternityLeave" },
                new LeaveTypeAssignment { LeaveType = "Unpaid Leave", AssignedDays = 30, Accrual = "As needed", CarryOver = false, ColorClass = "dark", FirebaseKey = "unpaidLeave" }
            };

            return defaultAssignments;
        }

        private async Task UpdateLeaveAssignmentsInFirestore(QuickSetModel model)
        {
            try
            {
                // Get all employee assignment documents using FirestoreService
                var assignments = await _firestoreService.GetAllLeaveAssignmentsAsync();
                int assignmentCount = assignments.Count; // Store count in variable

                foreach (var assignment in assignments)
                {
                    var documentId = assignment.Key;
                    var updateData = new Dictionary<string, object>
            {
                { "Annual", model.AnnualDays },
                { "Sick", model.SickDays },
                { "Casual", model.CasualDays },
                { "Maternity", model.MaternityDays },
                { "Paternity", model.PaternityDays },
                { "Unpaid", model.UnpaidDays },
                { "LastUpdated", DateTime.UtcNow }
            };

                    // Update the document using FirestoreService
                    await _firestoreService.UpdateLeaveAssignmentDocumentAsync(documentId, updateData);
                }

                Console.WriteLine($"Updated {assignmentCount} leave assignment documents");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating leave assignments: {ex}");
                throw;
            }
        }
        private async Task UpdateAllEmployeesLeaveBalances(QuickSetModel model)
        {
            try
            {
                // Get all employees from Firestore
                var employeesSnapshot = await _firestoreService.GetEmployeesAsync();

                foreach (var employeeDoc in employeesSnapshot.Documents)
                {
                    var employeeId = employeeDoc.Id;

                    // Update leave balances for this employee
                    var leaveBalances = new Dictionary<string, object>
                    {
                        { "annualLeave", model.AnnualDays },
                        { "sickLeave", model.SickDays },
                        { "casualLeave", model.CasualDays },
                        { "maternityLeave", model.MaternityDays },
                        { "paternityLeave", model.PaternityDays },
                        { "unpaidLeave", model.UnpaidDays }
                    };

                    await _firestoreService.UpdateEmployeeLeaveBalancesAsync(employeeId, leaveBalances);
                }

                Console.WriteLine($"Updated leave balances for {employeesSnapshot.Count} employees");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateAllEmployeesLeaveBalances: {ex}");
                throw;
            }
        }
    }
}