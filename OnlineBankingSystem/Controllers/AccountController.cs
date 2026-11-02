
using Microsoft.AspNetCore.Mvc;
using OnlineBankingSystem.DTOs.Authentication;
using OnlineBankingSystem.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace OnlineBankingSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthService _authService;
        public AccountController(AuthService authService)
        {
            _authService = authService;
        }

        // =========================================================
        // LOGIN PAGE - GET
        // =========================================================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // =========================================================
        // LOGIN POST
        // Username aur password verify karna
        // =========================================================
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            // -----------------------------------------
            // MODEL VALIDATION
            // -----------------------------------------
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            try
            {
                // -----------------------------------------
                // AUTH SERVICE SE LOGIN
                // -----------------------------------------
                var response = await _authService.Login(dto);

                // -----------------------------------------
                // JWT TOKEN VALIDATION
                // -----------------------------------------
                if (response == null || string.IsNullOrWhiteSpace(response.Token))
                {
                    ModelState.AddModelError(string.Empty,
                        "Invalid username or password. Please try again.");

                    return View(dto);
                }

                // -----------------------------------------
                // JWT TOKEN SESSION MEIN SAVE
                // -----------------------------------------
                HttpContext.Session.SetString("JwtToken",response.Token);

                // -----------------------------------------
                // USER INFORMATION SESSION MEIN SAVE
                // -----------------------------------------
                HttpContext.Session.SetString("UserName",response.UserName);

                HttpContext.Session.SetString("Role",response.Role);

                // -----------------------------------------
                // CREATE AUTHENTICATED MVC USER
                // -----------------------------------------
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, response.UserName),
                    new Claim(ClaimTypes.Role, response.Role)
                };

                var identity = new ClaimsIdentity(claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme, principal);

                // -----------------------------------------
                // LOGIN SUCCESS
                // Dashboard par redirect
                // -----------------------------------------
                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception)
            {
                // -----------------------------------------
                // LOGIN FAILED
                // Generic error show karein
                // -----------------------------------------
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid username or password. Please try again.");

                return View(dto);
            }
        }

        // =========================================================
        // LOGOUT
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            // -----------------------------------------
            // AUTHENTICATION COOKIE REMOVE
            // -----------------------------------------
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            // -----------------------------------------
            // SESSION DATA CLEAR
            // -----------------------------------------
            HttpContext.Session.Clear();

            // -----------------------------------------
            // LOGIN PAGE PAR WAPAS
            // -----------------------------------------
            return RedirectToAction("Login", "Account");
        }
    }
}
