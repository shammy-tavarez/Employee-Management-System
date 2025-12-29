using EMS.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.DAL
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets (tables in your database)
        public DbSet<UserLogin> UserLogins { get; set; }
        public DbSet<RoleMaster> RoleMasters { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RoleMaster>(entity =>
            {
                entity.ToTable("RoleMaster");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.RoleId)
                      .IsRequired();

                // ✅ Seed data
                entity.HasData(
                    new RoleMaster { Id = 1, Name = "HR", RoleId = 1 },
                    new RoleMaster { Id = 2, Name = "SuperAdmin", RoleId = 2 },
                     new RoleMaster { Id = 3, Name = "Developer", RoleId = 3 },
                      new RoleMaster { Id = 4, Name = "Manager", RoleId = 4 },
                       new RoleMaster { Id = 5, Name = "ITAdmin", RoleId = 5 }
                );
            });
        }
    }
}


//Package Purpose

//Microsoft.EntityFrameworkCore → Base package for EF Core.

//Microsoft.EntityFrameworkCore.SqlServer → Provider for SQL Server (use another provider if you’re using MySQL, PostgreSQL, etc.).

//Microsoft.EntityFrameworkCore.Tools → Required for migrations (Add-Migration, Update-Database).