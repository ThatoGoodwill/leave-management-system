using Microsoft.AspNetCore.Mvc;
using FIREBASEASPMVC.Models;
using FIREBASEASPMVC.Interfaces;
using FIREBASEASPMVC.Services;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace FIREBASEASPMVC.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ILogger<EmployeeController> _logger;
        private readonly IAuthService _authService;

        public EmployeeController(IEmployeeRepository employeeRepository, ILogger<EmployeeController> logger, IAuthService authService)
        {
            _employeeRepository = employeeRepository;
            _logger = logger;
            _authService = authService;
            _logger.LogInformation("EmployeeController initialized");
        }

        public async Task<IActionResult> Index()
        {
            var userSession = await _authService.GetCurrentUserAsync();
            if (userSession?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            // Set ViewData for layout sidebar
            ViewData["UserFirstName"] = userSession.FirstName;
            ViewData["UserLastName"] = userSession.LastName;
            ViewData["UserDisplayName"] = userSession.DisplayName;
            ViewData["UserRole"] = userSession.Role;
            ViewData["UserDepartment"] = userSession.Department;

            _logger.LogInformation("Loading employee index page");
            try
            {
                var employees = await _employeeRepository.GetAllEmployees();
                _logger.LogInformation($"Loaded {employees.Count} employees");
                return View(employees);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading employees");
                ViewBag.Error = "Error loading employees. Check console for details.";
                return View(new List<Employee>());
            }
        }

        // GET: Employee/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            var userSession = await _authService.GetCurrentUserAsync();
            if (userSession?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            // Set ViewData for layout sidebar
            ViewData["UserFirstName"] = userSession.FirstName;
            ViewData["UserLastName"] = userSession.LastName;
            ViewData["UserDisplayName"] = userSession.DisplayName;
            ViewData["UserRole"] = userSession.Role;
            ViewData["UserDepartment"] = userSession.Department;

            if (string.IsNullOrEmpty(id))
            {
                TempData["Error"] = "Employee ID is required.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var employee = await _employeeRepository.GetEmployeeById(id);
                if (employee == null)
                {
                    TempData["Error"] = "Employee not found.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogInformation($"Displaying details for employee: {employee.FirstName} {employee.LastName}");
                return View(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading employee details for ID: {id}");
                TempData["Error"] = "Error loading employee details. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Employee/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var userSession = await _authService.GetCurrentUserAsync();
            if (userSession?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            // Set ViewData for layout sidebar
            ViewData["UserFirstName"] = userSession.FirstName;
            ViewData["UserLastName"] = userSession.LastName;
            ViewData["UserDisplayName"] = userSession.DisplayName;
            ViewData["UserRole"] = userSession.Role;
            ViewData["UserDepartment"] = userSession.Department;

            _logger.LogInformation("Displaying Create employee form");
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            var userSession = await _authService.GetCurrentUserAsync();
            if (userSession?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            // Set ViewData for layout sidebar
            ViewData["UserFirstName"] = userSession.FirstName;
            ViewData["UserLastName"] = userSession.LastName;
            ViewData["UserDisplayName"] = userSession.DisplayName;
            ViewData["UserRole"] = userSession.Role;
            ViewData["UserDepartment"] = userSession.Department;

            if (ModelState.IsValid)
            {
                try
                {
                    // Generate EmployeeID if not provided
                    if (string.IsNullOrEmpty(employee.EmployeeID))
                    {
                        employee.EmployeeID = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
                    }

                    await _employeeRepository.AddEmployee(employee);
                    TempData["Success"] = $"Employee '{employee.FirstName} {employee.LastName}' created successfully!";
                    _logger.LogInformation($"Created new employee: {employee.FirstName} {employee.LastName} ({employee.EmployeeID})");
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating employee");
                    ModelState.AddModelError("", $"Error saving employee: {ex.Message}");
                }
            }
            else
            {
                _logger.LogWarning("Create employee form validation failed");
            }

            return View(employee);
        }

        // GET: Employee/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var userSession = await _authService.GetCurrentUserAsync();
            if (userSession?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            // Set ViewData for layout sidebar
            ViewData["UserFirstName"] = userSession.FirstName;
            ViewData["UserLastName"] = userSession.LastName;
            ViewData["UserDisplayName"] = userSession.DisplayName;
            ViewData["UserRole"] = userSession.Role;
            ViewData["UserDepartment"] = userSession.Department;

            if (string.IsNullOrEmpty(id))
            {
                TempData["Error"] = "Employee ID is required.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var employee = await _employeeRepository.GetEmployeeById(id);
                if (employee == null)
                {
                    TempData["Error"] = "Employee not found.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogInformation($"Displaying edit form for employee: {employee.FirstName} {employee.LastName}");
                return View(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading employee for edit with ID: {id}");
                TempData["Error"] = "Error loading employee for editing. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Employee employee)
        {
            var userSession = await _authService.GetCurrentUserAsync();
            if (userSession?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            // Set ViewData for layout sidebar
            ViewData["UserFirstName"] = userSession.FirstName;
            ViewData["UserLastName"] = userSession.LastName;
            ViewData["UserDisplayName"] = userSession.DisplayName;
            ViewData["UserRole"] = userSession.Role;
            ViewData["UserDepartment"] = userSession.Department;

            if (id != employee.Id)
            {
                TempData["Error"] = "Employee ID mismatch.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Get the existing employee to preserve fields that shouldn't be edited
                    var existingEmployee = await _employeeRepository.GetEmployeeById(id);
                    if (existingEmployee != null)
                    {
                        // Preserve fields that shouldn't be changed
                        employee.Gender = existingEmployee.Gender;
                        employee.CreatedAt = existingEmployee.CreatedAt;
                        employee.EmployeeID = existingEmployee.EmployeeID;

                        // Check if email changed - update in Firebase Auth if it did
                        if (existingEmployee.EmailAddress != employee.EmailAddress)
                        {
                            bool authUpdated = await _authService.UpdateUserEmailAsync(existingEmployee.EmailAddress, employee.EmailAddress);
                            if (!authUpdated)
                            {
                                _logger.LogWarning($"Could not update email in Auth from {existingEmployee.EmailAddress} to {employee.EmailAddress}");
                            }
                        }
                    }

                    var success = await _employeeRepository.UpdateEmployee(employee);
                    if (success)
                    {
                        TempData["Success"] = $"Employee '{employee.FirstName} {employee.LastName}' updated successfully!";
                        _logger.LogInformation($"Updated employee: {employee.FirstName} {employee.LastName} ({employee.EmployeeID})");
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error updating employee. Please try again.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error updating employee with ID: {id}");
                    ModelState.AddModelError("", $"Error updating employee: {ex.Message}");
                }
            }
            else
            {
                _logger.LogWarning("Edit employee form validation failed");
            }

            return View(employee);
        }

        // GET: Employee/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            var userSession = await _authService.GetCurrentUserAsync();
            if (userSession?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            // Set ViewData for layout sidebar
            ViewData["UserFirstName"] = userSession.FirstName;
            ViewData["UserLastName"] = userSession.LastName;
            ViewData["UserDisplayName"] = userSession.DisplayName;
            ViewData["UserRole"] = userSession.Role;
            ViewData["UserDepartment"] = userSession.Department;

            if (string.IsNullOrEmpty(id))
            {
                TempData["Error"] = "Employee ID is required.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var employee = await _employeeRepository.GetEmployeeById(id);
                if (employee == null)
                {
                    TempData["Error"] = "Employee not found.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogInformation($"Displaying delete confirmation for employee: {employee.FirstName} {employee.LastName}");
                return View(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading employee for deletion with ID: {id}");
                TempData["Error"] = "Error loading employee for deletion. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var userSession = await _authService.GetCurrentUserAsync();
            if (userSession?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(id))
            {
                TempData["Error"] = "Employee ID is required.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // First get the employee to delete from auth and show in success message
                var employee = await _employeeRepository.GetEmployeeById(id);
                if (employee == null)
                {
                    TempData["Error"] = "Employee not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Delete from Firebase Auth first
                bool authDeleted = await _authService.DeleteUserAsync(employee.EmailAddress);
                if (!authDeleted)
                {
                    _logger.LogWarning($"Could not delete user from Auth for email: {employee.EmailAddress}");
                }

                // Delete from Firestore database
                var success = await _employeeRepository.DeleteEmployee(id);
                if (success)
                {
                    TempData["Success"] = $"Employee '{employee.FirstName} {employee.LastName}' deleted successfully from database!";
                    _logger.LogInformation($"Deleted employee: {employee.FirstName} {employee.LastName} ({employee.EmployeeID}) from database");

                    if (!authDeleted)
                    {
                        TempData["Warning"] = "Note: User may still exist in Firebase Authentication. Manual cleanup may be required.";
                    }
                }
                else
                {
                    TempData["Error"] = "Error deleting employee from database. Please try again.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting employee with ID: {id}");
                TempData["Error"] = "Error deleting employee. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}