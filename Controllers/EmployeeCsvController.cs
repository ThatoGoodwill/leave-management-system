using Microsoft.AspNetCore.Mvc;
using FIREBASEASPMVC.Models;
using FIREBASEASPMVC.Interfaces; // Add this
using Microsoft.Extensions.Logging;
using System;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;
using Firebase.Auth;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Google.Cloud.Firestore;
using FIREBASEASPMVC.Services;
using System.Text;

namespace FIREBASEASPMVC.Controllers
{
    public class EmployeeCsvController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository; // Change to interface
        private readonly ILogger<EmployeeCsvController> _logger;
        private readonly FirebaseAuthProvider _firebaseAuth;
        private readonly FirestoreDb _firestoreDb;
        private readonly IAuthService _authService;

        // Update constructor to use interface
        public EmployeeCsvController(IEmployeeRepository employeeRepository, // Change parameter type
                                   ILogger<EmployeeCsvController> logger,
                                   FirestoreService firestoreService,
                                   IAuthService authService)
        {
            _employeeRepository = employeeRepository;
            _logger = logger;
            _firebaseAuth = new FirebaseAuthProvider(new FirebaseConfig("AIzaSyDaeZPLg5P7UpqKG91cMtf3MDWhID-ahvk"));
            _firestoreDb = firestoreService.GetFirestoreDb();
            _authService = authService;
        }

        [HttpGet]
        public async Task<IActionResult> Upload()
        {
            var userSession = await _authService.GetCurrentUserAsync();
            if (userSession?.IsAuthenticated != true || (userSession.Role != "Admin" && userSession.Role != "HR"))
            {
                TempData["Error"] = "Access denied. Only Admin and HR can import employees.";
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            var userSession = await _authService.GetCurrentUserAsync();
            if (userSession?.IsAuthenticated != true || (userSession.Role != "Admin" && userSession.Role != "HR"))
            {
                TempData["Error"] = "Access denied. Only Admin and HR can import employees.";
                return RedirectToAction("Index", "Home");
            }

            var validationResults = new List<CsvValidationResult>();
            var successCount = 0;
            var errorCount = 0;

            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Please select a CSV file to upload.";
                return View();
            }

            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (fileExtension != ".csv")
            {
                TempData["Error"] = "Only CSV files are allowed.";
                return View();
            }

            try
            {
                using (var reader = new StreamReader(file.OpenReadStream()))
                {
                    string headerLine = await reader.ReadLineAsync();
                    if (string.IsNullOrEmpty(headerLine))
                    {
                        TempData["Error"] = "CSV file is empty.";
                        return View();
                    }

                    // FIXED: Use proper CSV parsing for header and allow flexible spacing
                    var expectedHeaders = new[] { "FirstName", "LastName", "EmailAddress", "Role", "Department", "Gender", "Password" };
                    var actualHeaders = ParseCsvLine(headerLine).Select(h => h.Trim()).ToArray();

                    // More flexible header validation
                    if (actualHeaders.Length != expectedHeaders.Length)
                    {
                        TempData["Error"] = $"Invalid CSV header. Expected {expectedHeaders.Length} columns but found {actualHeaders.Length}. Required columns: {string.Join(", ", expectedHeaders)}";
                        return View();
                    }

                    // Check if headers match (case insensitive and allowing minor formatting differences)
                    bool headersMatch = true;
                    for (int i = 0; i < expectedHeaders.Length; i++)
                    {
                        if (!string.Equals(actualHeaders[i], expectedHeaders[i], StringComparison.OrdinalIgnoreCase))
                        {
                            headersMatch = false;
                            break;
                        }
                    }

                    if (!headersMatch)
                    {
                        TempData["Error"] = $"Invalid CSV header. Expected: {string.Join(", ", expectedHeaders)}. Found: {string.Join(", ", actualHeaders)}";
                        return View();
                    }

                    int lineNumber = 1;
                    var processedEmails = new HashSet<string>();

                    while (!reader.EndOfStream)
                    {
                        lineNumber++;
                        var line = await reader.ReadLineAsync();

                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        var validationResult = new CsvValidationResult { LineNumber = lineNumber, RawData = line };

                        // Use proper CSV parsing that handles quoted fields
                        var values = ParseCsvLine(line);

                        if (values.Length != 7)
                        {
                            validationResult.IsValid = false;
                            validationResult.Errors.Add($"Expected 7 columns but found {values.Length}");
                            validationResults.Add(validationResult);
                            errorCount++;
                            continue;
                        }

                        for (int i = 0; i < values.Length; i++)
                        {
                            values[i] = values[i]?.Trim().Trim('"'); // Remove quotes if present
                        }

                        var firstName = values[0];
                        var lastName = values[1];
                        var emailAddress = values[2];
                        var role = values[3];
                        var department = values[4];
                        var gender = values[5];
                        var password = values[6];

                        // Validation
                        if (string.IsNullOrWhiteSpace(firstName))
                            validationResult.Errors.Add("First Name is required");

                        if (string.IsNullOrWhiteSpace(lastName))
                            validationResult.Errors.Add("Last Name is required");

                        if (string.IsNullOrWhiteSpace(emailAddress))
                            validationResult.Errors.Add("Email Address is required");
                        else if (!IsValidEmail(emailAddress))
                            validationResult.Errors.Add("Invalid email format");

                        if (string.IsNullOrWhiteSpace(role))
                            validationResult.Errors.Add("Role is required");

                        if (string.IsNullOrWhiteSpace(department))
                            validationResult.Errors.Add("Department is required");

                        if (string.IsNullOrWhiteSpace(gender))
                            validationResult.Errors.Add("Gender is required");
                        else if (gender.ToLower() != "male" && gender.ToLower() != "female")
                            validationResult.Errors.Add("Gender must be 'Male' or 'Female'");

                        if (string.IsNullOrWhiteSpace(password))
                            validationResult.Errors.Add("Password is required");
                        else if (password.Length < 6)
                            validationResult.Errors.Add("Password must be at least 6 characters");

                        // Check for duplicate email in current file
                        if (!string.IsNullOrEmpty(emailAddress))
                        {
                            if (processedEmails.Contains(emailAddress.ToLower()))
                            {
                                validationResult.Errors.Add($"Duplicate email address in file");
                            }
                            else
                            {
                                processedEmails.Add(emailAddress.ToLower());
                            }
                        }

                        // Check if email exists in database
                        if (validationResult.Errors.Count == 0 && !string.IsNullOrEmpty(emailAddress))
                        {
                            bool emailExists = await CheckEmailExists(emailAddress);
                            if (emailExists)
                            {
                                validationResult.Errors.Add($"Email already exists in system");
                            }
                        }

                        validationResult.IsValid = validationResult.Errors.Count == 0;

                        if (validationResult.IsValid)
                        {
                            try
                            {
                                _logger.LogInformation("Attempting to create Firebase user for: {Email}", emailAddress);

                                // Step 1: Create Firebase Auth user
                                FirebaseAuthLink authResult = null;
                                try
                                {
                                    authResult = await _firebaseAuth.CreateUserWithEmailAndPasswordAsync(emailAddress, password);
                                    _logger.LogInformation("Firebase user created successfully: {Email}", emailAddress);
                                }
                                catch (FirebaseAuthException authEx)
                                {
                                    // If Firebase auth fails, check if it's because user already exists
                                    if (authEx.Reason == AuthErrorReason.EmailExists)
                                    {
                                        _logger.LogWarning("Firebase user already exists: {Email}", emailAddress);
                                        // Continue with Firestore creation since user might exist in Auth but not in Firestore
                                    }
                                    else
                                    {
                                        throw; // Re-throw other auth errors
                                    }
                                }

                                // Step 2: Create Firestore employee record
                                var employee = new Employee
                                {
                                    EmployeeID = Guid.NewGuid().ToString(),
                                    FirstName = firstName,
                                    LastName = lastName,
                                    EmailAddress = emailAddress,
                                    Role = role,
                                    Department = department,
                                    Gender = gender,
                                    CreatedAt = DateTime.UtcNow,
                                    // FirebaseUID = authResult?.User?.LocalId // This might be null if user already existed
                                };

                                await _employeeRepository.AddEmployee(employee);
                                successCount++;
                                _logger.LogInformation("Employee record created successfully: {Email}", emailAddress);
                            }
                            catch (FirebaseAuthException authEx)
                            {
                                _logger.LogError(authEx, "Firebase Auth Exception for {Email}. Reason: {Reason}, Message: {Message}",
                                    emailAddress, authEx.Reason, authEx.Message);

                                validationResult.IsValid = false;
                                validationResult.Errors.Add($"Firebase Auth Error: {GetFriendlyAuthError(authEx.Reason)}");
                                errorCount++;
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "System error creating user for {Email}", emailAddress);
                                validationResult.IsValid = false;
                                validationResult.Errors.Add($"System error: {ex.Message}");
                                errorCount++;
                            }
                        }
                        else
                        {
                            errorCount++;
                        }

                        validationResults.Add(validationResult);
                    }
                }

                // Prepare results for display
                var errorResults = validationResults.Where(r => !r.IsValid).ToList();

                if (errorCount > 0 && successCount > 0)
                {
                    TempData["Warning"] = $"Import completed with {successCount} successful and {errorCount} errors.";
                    if (errorResults.Any())
                    {
                        TempData["ValidationResults"] = System.Text.Json.JsonSerializer.Serialize(errorResults.Take(10).ToList());
                    }
                }
                else if (errorCount > 0)
                {
                    TempData["Error"] = $"Import failed with {errorCount} errors.";
                    if (errorResults.Any())
                    {
                        TempData["ValidationResults"] = System.Text.Json.JsonSerializer.Serialize(errorResults.Take(10).ToList());
                    }
                }
                else
                {
                    TempData["Success"] = $"Success! {successCount} employees added.";
                }

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing CSV file");
                TempData["Error"] = $"Error processing file: {ex.Message}";
                return View();
            }
        }

        private string[] ParseCsvLine(string line)
        {
            var values = new List<string>();
            var current = new StringBuilder();
            var inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    // Handle escaped quotes ("")
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++; // Skip next quote
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    values.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            // Add the last field
            values.Add(current.ToString());

            return values.ToArray();
        }

        private async Task<bool> CheckEmailExists(string email)
        {
            try
            {
                CollectionReference employeesRef = _firestoreDb.Collection("employees");
                Query query = employeesRef.WhereEqualTo("EmailAddress", email.ToLower());
                QuerySnapshot querySnapshot = await query.GetSnapshotAsync();
                return querySnapshot.Count > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking email existence for: {Email}", email);
                return false;
            }
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                return Regex.IsMatch(email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private string GetFriendlyAuthError(AuthErrorReason reason)
        {
            return reason switch
            {
                AuthErrorReason.EmailExists => "Email already registered in Firebase Authentication",
                AuthErrorReason.WeakPassword => "Password is too weak. Use a stronger password",
                AuthErrorReason.InvalidEmailAddress => "Invalid email address format",
                AuthErrorReason.MissingPassword => "Password is required",
                AuthErrorReason.UnknownEmailAddress => "Email not found",
                AuthErrorReason.WrongPassword => "Incorrect password",
                AuthErrorReason.UserDisabled => "User account is disabled",
                _ => $"Authentication failed: {reason}"
            };
        }
    }

    public class CsvValidationResult
    {
        public int LineNumber { get; set; }
        public string RawData { get; set; }
        public bool IsValid { get; set; } = true;
        public List<string> Errors { get; set; } = new List<string>();
    }
}