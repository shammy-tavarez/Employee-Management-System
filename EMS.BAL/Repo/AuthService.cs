using EMS.DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace EMS.BAL.Repo
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private const int MaxFailedAttempts = 3;
        private const int LockoutMinutes = 15;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(string Message, ClaimsPrincipal? Principal)> LoginAsync(string email, string password)
        {
            var user = await _context.UserLogins.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return ("Invalid Email or Password", null);

            // Lockout check
            if (user.IsLocked && user.LockoutEndTime > DateTime.UtcNow)
                return ($"Account locked until {user.LockoutEndTime}", null);

            // Password check (⚠️ should use hashing in real app)
            if (user.PasswordHash != password)
            {
                user.FailedLoginAttempts++;
                if (user.FailedLoginAttempts >= MaxFailedAttempts)
                {
                    user.IsLocked = true;
                    user.LockoutEndTime = DateTime.Now.AddMinutes(LockoutMinutes);

                }
                await _context.SaveChangesAsync();
                return ("Invalid Email or Password", null);
            }

            // ✅ Success
            user.FailedLoginAttempts = 0;
            user.IsLocked = false;
            user.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Build ClaimsPrincipal
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Email),
           new Claim(ClaimTypes.Role, user.RoleId.ToString())
        };

            var identity = new ClaimsIdentity(claims, "MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            return ("Login successful", principal);
        }
    }
}
