using Microsoft.AspNetCore.Mvc;
using FIREBASEASPMVC.Models;
using FIREBASEASPMVC.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace FIREBASEASPMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IAuthService authService, ILogger<AccountController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            var currentUser = _authService.GetCurrentUserAsync().Result;
            if (currentUser?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var userSession = await _authService.LoginAsync(model.EmailAddress, model.Password);

                if (userSession.IsAuthenticated)
                {
                    _logger.LogInformation("User {Email} logged in successfully as {Role}",
                        model.EmailAddress, userSession.Role);

                    TempData["Success"] = $"Welcome back, {userSession.DisplayName}!";

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Login failed. Please check your credentials and try again.");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Login failed for email: {Email}", model.EmailAddress);
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var userSession = await _authService.GetCurrentUserAsync();
            await _authService.LogoutAsync();

            if (userSession?.IsAuthenticated == true)
            {
                _logger.LogInformation("User {Email} logged out", userSession.Email);
            }

            TempData["Success"] = "You have been logged out successfully.";
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userSession = await _authService.GetCurrentUserAsync();
            if (userSession?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(userSession);
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
    }
}