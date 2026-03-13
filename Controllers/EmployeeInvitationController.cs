using Microsoft.AspNetCore.Mvc;
using FIREBASEASPMVC.Models;
using Microsoft.Extensions.Logging;
using System.Net.Mail;
using System.Net;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FIREBASEASPMVC.Controllers
{
    public class EmployeeInvitationController : Controller
    {
        private readonly ILogger<EmployeeInvitationController> _logger;

        public EmployeeInvitationController(ILogger<EmployeeInvitationController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Step 1: Load the page with the form
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendInvitations(List<EmployeeInvitationModel> employees)
        {
            // Step 2: Loop through each employee
            foreach (var employee in employees)
            {
                try
                {
                    // Step 3: Create the email message
                    var message = new MailMessage();
                    message.To.Add(employee.EmailAddress);
                    message.From = new MailAddress("princepromisesemosa@gmail.com", "Leave Pulse"); // your Gmail
                    message.Subject = "Your Employee Account Details";
                    message.Body = $"Hello {employee.FirstName},\n\n" +
                                   $"Your account has been created.\n" +
                                   $"Email: {employee.EmailAddress}\n" +
                                   $"Password: {employee.Password}\n\n" +
                                   $"Please log in at [Your App URL].";
                    message.IsBodyHtml = false;

                    // Step 4: SMTP client - place your Gmail credentials here
                    using (var smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new NetworkCredential("princepromisesemosa@gmail.com", "ytyf prov eqaw asvs");
                        smtp.EnableSsl = true;

                        // Step 5: Send the email
                        await smtp.SendMailAsync(message);
                    }

                    // Step 6: Log success
                    _logger.LogInformation($"Invitation sent to {employee.EmailAddress}");
                }
                catch (SmtpException smtpEx)
                {
                    _logger.LogError(smtpEx, $"SMTP error for {employee.EmailAddress}: {smtpEx.Message}");
                }
                catch (System.Exception ex)
                {
                    _logger.LogError(ex, $"Failed to send email to {employee.EmailAddress}: {ex.Message}");
                }
            }

            TempData["Success"] = "Invitations sent successfully!";
            return RedirectToAction("Index");
        }
    }
}
