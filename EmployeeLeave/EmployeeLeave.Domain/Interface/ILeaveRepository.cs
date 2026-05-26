using EmployeeLeave.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeLeave.Domain.Interface
{
    internal interface ILeaveRepository
    {
        Task AddLeaveAsync(LeaveRequest request);
        Task<LeaveRequest> GetRequestById(int id);
        Task SaveChangesAsync();
    }
}
