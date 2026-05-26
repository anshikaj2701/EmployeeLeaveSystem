using EmployeeLeave.Domain.Common;
using EmployeeLeave.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace EmployeeLeave.Persistence
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    Name = "Anshika",
                    Email = "anshika@gmail.com"
                },
                new Employee
                {
                    Id = 2,
                    Name = "Harsh",
                    Email = "Harsh@gmail.com"
                }
                );
            modelBuilder.Entity<LeaveRequest>().HasData(
                new LeaveRequest
                {
                    Id = 1,
                    EmployeeId = 1,
                    FromDate = new DateOnly(2026, 5, 26),
                    ToDate = new DateOnly(2026, 5, 28),
                    Reason = "Vacation",
                    Status = "Pending"
                },
                new LeaveRequest
                {
                    Id = 2,
                    EmployeeId = 2,
                    FromDate = new DateOnly(2026, 6, 1),
                    ToDate = new DateOnly(2026, 6, 2),
                    Reason = "Medical",
                    Status = "Approved"
                });
            
        }public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) 
        {
            var entries = ChangeTracker.Entries<AuditableEntity>();
            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedDate = DateTime.Now;
                }
                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.LastModifiedDate = DateTime.Now;
                }
            }return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
