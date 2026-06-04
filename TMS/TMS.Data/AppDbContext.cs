using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.Data.Entities;

namespace TMS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<TravelRequest> TravelRequests { get; set; }

        public DbSet<TravelApproval> TravelApprovals { get; set; }

        public DbSet<TravelPolicy> TravelPolicies { get; set; }

        public DbSet<Itinerary> Itineraries { get; set; }

        public DbSet<Expense> Expenses { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Role → Users
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Department → Users
            modelBuilder.Entity<User>()
                .HasOne(u => u.Department)
                .WithMany(d => d.Users)
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Department → Manager
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Manager)
                .WithMany()
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // User → TravelRequests
            modelBuilder.Entity<TravelRequest>()
                .HasOne(t => t.User)
                .WithMany(u => u.TravelRequests)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Department → TravelRequests
            modelBuilder.Entity<TravelRequest>()
                .HasOne(t => t.Department)
                .WithMany(d => d.TravelRequests)
                .HasForeignKey(t => t.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // TravelRequest → TravelApprovals
            modelBuilder.Entity<TravelApproval>()
                .HasOne(a => a.TravelRequest)
                .WithMany(t => t.TravelApprovals)
                .HasForeignKey(a => a.TravelRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // Approver User → TravelApprovals
            modelBuilder.Entity<TravelApproval>()
                .HasOne(a => a.Approver)
                .WithMany(u => u.TravelApprovals)
                .HasForeignKey(a => a.ApproverId)
                .OnDelete(DeleteBehavior.Restrict);

            // Department → TravelPolicies
            modelBuilder.Entity<TravelPolicy>()
                .HasOne(p => p.Department)
                .WithMany(d => d.TravelPolicies)
                .HasForeignKey(p => p.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // TravelRequest → Itineraries
            modelBuilder.Entity<Itinerary>()
                .HasOne(i => i.TravelRequest)
                .WithMany(t => t.Itineraries)
                .HasForeignKey(i => i.TravelRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // TravelRequest → Expenses
            modelBuilder.Entity<Expense>()
                .HasOne(e => e.TravelRequest)
                .WithMany(t => t.Expenses)
                .HasForeignKey(e => e.TravelRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // User → Expenses
            modelBuilder.Entity<Expense>()
                .HasOne(e => e.User)
                .WithMany(u => u.Expenses)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // User → AuditLogs
            modelBuilder.Entity<AuditLog>()
                .HasOne(a => a.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Unique Email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Unique Role Name
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.RoleName)
                .IsUnique();

            // Unique Department Name
            modelBuilder.Entity<Department>()
                .HasIndex(d => d.DepartmentName)
                .IsUnique();

            // Decimal precision
            modelBuilder.Entity<TravelRequest>()
                .Property(t => t.EstimatedBudget)
                .HasPrecision(18, 2);

            modelBuilder.Entity<TravelPolicy>()
                .Property(p => p.MaxBudget)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Expense>()
                .Property(e => e.Amount)
                .HasPrecision(18, 2);
        }
    }
}
