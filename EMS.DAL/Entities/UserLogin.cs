using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.DAL.Entities
{
    public class UserLogin
    {
        public int Id { get; set; }  // Primary Key
        public int EmpId { get; set; }   // Link to Employee table
        public string Email { get; set; }  // Unique username (Email)
        public string PasswordHash { get; set; }  // Store hashed password
        public int RoleId { get; set; }  // Link to Role table
        // Login security fields
        public int FailedLoginAttempts { get; set; }  // Count failed attempts
        public bool IsLocked { get; set; }  // True if account is locked
        public DateTime? LockoutEndTime { get; set; }  // When lockout expires

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLogin { get; set; }
    }
}
