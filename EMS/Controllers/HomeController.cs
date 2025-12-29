using EMS.DAL;
using EMS.Helper;
using EMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Diagnostics;
using System.Security.Claims;

namespace EMS.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly CurrentUserService _currentUser;
        private readonly ApplicationDbContext _context;
        public HomeController(CurrentUserService currentUser, ApplicationDbContext context)
        {
            _currentUser = currentUser;
            _context = context;
        }

        public IActionResult Index()
        {
            var email = _currentUser.Email;
            return View();
        }

        public IActionResult Dashboard()
        {
            var email = _currentUser.Email;
            var role = _currentUser.Role;
            var roleName = _context.RoleMasters
     .Where(x => x.RoleId == Convert.ToInt32(role))
     .Select(x => x.Name)
     .FirstOrDefault();
            // ✅ Store extra data in session
            HttpContext.Session.SetString("UserName", email);
            HttpContext.Session.SetString("RoleName", roleName);
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
