using EmployeeLeave.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeLeave.Persistence.Configuration
{
    public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
    {
        public void Configure(EntityTypeBuilder<LeaveRequest> builder)
        {
            builder.HasKey(l => l.Id);
            builder.Property(l=>l.Reason).IsRequired().HasMaxLength(250);
            builder.Property(l => l.Status).IsRequired().HasMaxLength(50);
            builder.Property(l => l.FromDate).IsRequired();
            builder.Property(l => l.ToDate).IsRequired();
            builder.HasOne<Employee>().WithMany()
                .HasForeignKey(l => l.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
