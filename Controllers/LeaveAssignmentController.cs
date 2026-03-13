using Microsoft.AspNetCore.Mvc;
using FIREBASEASPMVC.Interfaces;
using FIREBASEASPMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Controllers
{
    public class LeaveAssignmentController : Controller
    {
        private readonly ILeaveAssignmentService _leaveAssignmentService;
        private readonly IEmployeeRepository _employeeRepository;

        public LeaveAssignmentController(ILeaveAssignmentService leaveAssignmentService, IEmployeeRepository employeeRepository)
        {
            _leaveAssignmentService = leaveAssignmentService;
            _employeeRepository = employeeRepository;
        }

        // GET: Main page to assign leave days
        public async Task<IActionResult> Index(int year = 0)
        {
            if (year == 0) year = DateTime.Now.Year;

            var employees = await _employeeRepository.GetAllEmployees();
            var existingAssignments = await _leaveAssignmentService.GetAllAssignmentsAsync(year);

            // Create view model with all employees and their current assignments
            var viewModel = employees.Select(emp =>
            {
                var assignment = existingAssignments.FirstOrDefault(a => a.EmployeeId == emp.Id);

                if (assignment == null)
                {
                    // Create empty assignment for employees without one
                    assignment = new EmployeeLeaveAssignment
                    {
                        EmployeeId = emp.Id,
                        EmployeeName = $"{emp.FirstName} {emp.LastName}",
                        Department = emp.Department,
                        Year = year,
                        Annual = 0,
                        Sick = 0,
                        Casual = 0,
                        Maternity = 0,
                        Paternity = 0,
                        Unpaid = 0
                    };
                }

                return assignment;
            }).ToList();

            ViewBag.Year = year;
            return View(viewModel);
        }

        // POST: Bulk update all assignments
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkUpdate(List<EmployeeLeaveAssignment> assignments, int year)
        {
            if (assignments == null || !assignments.Any())
            {
                TempData["Error"] = "No data to update";
                return RedirectToAction("Index", new { year });
            }

            try
            {
                // Set assigned by and update timestamp
                foreach (var assignment in assignments)
                {
                    assignment.AssignedBy = User.Identity?.Name ?? "System";
                    assignment.Year = year;
                }

                var success = await _leaveAssignmentService.BulkUpdateAssignmentsAsync(assignments);

                if (success)
                {
                    TempData["Success"] = $"Successfully updated leave days for {assignments.Count} employees!";
                }
                else
                {
                    TempData["Error"] = "Failed to update some leave assignments.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating leave assignments: {ex.Message}";
            }

            return RedirectToAction("Index", new { year });
        }

        // GET: Edit individual employee assignment
        public async Task<IActionResult> Edit(string employeeId, int year = 0)
        {
            if (year == 0) year = DateTime.Now.Year;

            var employee = await _employeeRepository.GetEmployeeById(employeeId);
            if (employee == null)
            {
                TempData["Error"] = "Employee not found";
                return RedirectToAction("Index");
            }

            var assignment = await _leaveAssignmentService.GetEmployeeAssignmentAsync(employeeId, year);

            if (assignment == null)
            {
                // Create new assignment
                assignment = new EmployeeLeaveAssignment
                {
                    EmployeeId = employeeId,
                    EmployeeName = $"{employee.FirstName} {employee.LastName}",
                    Department = employee.Department,
                    Year = year
                };
            }

            ViewBag.Year = year;
            return View(assignment);
        }

        // POST: Update individual employee assignment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmployeeLeaveAssignment assignment)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Year = assignment.Year;
                return View(assignment);
            }

            try
            {
                assignment.AssignedBy = User.Identity?.Name ?? "System";
                await _leaveAssignmentService.CreateOrUpdateAssignmentAsync(assignment);

                TempData["Success"] = $"Leave days updated successfully for {assignment.EmployeeName}!";
                return RedirectToAction("Index", new { year = assignment.Year });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating leave days: {ex.Message}";
                ViewBag.Year = assignment.Year;
                return View(assignment);
            }
        }

        // GET: View all assignments
        public async Task<IActionResult> ViewAssignments(int year = 0)
        {
            if (year == 0) year = DateTime.Now.Year;

            var assignments = await _leaveAssignmentService.GetAllAssignmentsAsync(year);
            ViewBag.Year = year;

            return View(assignments);
        }
        // POST: Set same days for all employees
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetAllEmployees(int year, int annual, int sick, int casual, int maternity, int paternity, int unpaid)
        {
            try
            {
                var employees = await _employeeRepository.GetAllEmployees();
                var assignments = new List<EmployeeLeaveAssignment>();

                foreach (var employee in employees)
                {
                    var assignment = new EmployeeLeaveAssignment
                    {
                        EmployeeId = employee.EmployeeID,
                        EmployeeName = $"{employee.FirstName} {employee.LastName}",
                        Department = employee.Department,
                        Annual = annual,
                        Sick = sick,
                        Casual = casual,
                        Maternity = maternity,
                        Paternity = paternity,
                        Unpaid = unpaid,
                        Year = year,
                        AssignedBy = User.Identity?.Name ?? "System",
                        AssignedDate = Google.Cloud.Firestore.Timestamp.FromDateTime(DateTime.UtcNow),
                        LastUpdated = Google.Cloud.Firestore.Timestamp.FromDateTime(DateTime.UtcNow)
                    };

                    // Check if assignment exists to preserve ID
                    var existing = await _leaveAssignmentService.GetEmployeeAssignmentAsync(employee.EmployeeID, year);
                    if (existing != null)
                    {
                        assignment.Id = existing.Id;
                    }

                    assignments.Add(assignment);
                }

                var success = await _leaveAssignmentService.BulkUpdateAssignmentsAsync(assignments);

                if (success)
                {
                    TempData["Success"] = $"Successfully set same leave days for all {employees.Count} employees!";
                }
                else
                {
                    TempData["Error"] = "Failed to update some employee assignments.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error setting leave days for all employees: {ex.Message}";
            }

            return RedirectToAction("Index", new { year });
        }
    }
}