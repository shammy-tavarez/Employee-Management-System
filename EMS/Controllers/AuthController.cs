using EMS.BAL.Repo;
using EMS.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EMS.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();  
        }

        [ActionName("LoginAttempt")]

        public async Task<IActionResult> Login(string email, string password)
        {
            var (message, principal) = await _authService.LoginAsync(email, password);

            if (principal != null)
            {
                var roleIdClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
                if (roleIdClaim != null)
                {
                    int roleId = int.Parse(roleIdClaim.Value);
                    // now you have the RoleId
                }
                await HttpContext.SignInAsync("MyCookieAuth", principal);
                return RedirectToAction("Dashboard", "Home");
            }

            ViewBag.Error = message;
            return View();
        }
        public async Task<IActionResult> Logout()
        {
            // Sign out the user from the cookie
            await HttpContext.SignOutAsync("MyCookieAuth"); // 👈 must match the scheme

            // Redirect to login page (or home)
            return RedirectToAction("Login", "Auth");
        }
    }



}

