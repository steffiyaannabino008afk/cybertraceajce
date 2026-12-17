
using CYBERTRACE.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace CYBERTRACE.Controllers
{
    public class AdminController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<AdminLoginViewModel> _passwordHasher = new();
        private readonly string _adminUsername;
        private readonly string _passwordHash;

        public AdminController(IConfiguration configuration)
        {
            _configuration = configuration;

            _adminUsername = _configuration["Admin:Username"] ?? "";
            string configuredPassword = _configuration["Admin:Password"] ?? "";

            if (string.IsNullOrWhiteSpace(configuredPassword))
            {
                _passwordHash = "";
            }
            else
            {
                _passwordHash = _passwordHasher.HashPassword(
                    new AdminLoginViewModel(),
                    configuredPassword
                );
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index");
            }

            return View(new AdminLoginViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(AdminLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool usernameCorrect = string.Equals(
                model.Username.Trim(),
                _adminUsername,
                StringComparison.Ordinal
            );

            if (string.IsNullOrWhiteSpace(_adminUsername) ||
                string.IsNullOrWhiteSpace(_passwordHash))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Administrator login is not configured."
                );

                return View(model);
            }

            var passwordResult = _passwordHasher.VerifyHashedPassword(
                model,
                _passwordHash,
                model.Password
            );

            if (!usernameCorrect ||
                passwordResult == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid username or password."
                );

                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, _adminUsername),
                new Claim(ClaimTypes.Role, "Administrator")
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public IActionResult Index()
        {
            return Content("CYBERTRACE Admin Dashboard - Authenticated");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return Content("Access denied.");
        }

        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Login");
        }
    }
}
