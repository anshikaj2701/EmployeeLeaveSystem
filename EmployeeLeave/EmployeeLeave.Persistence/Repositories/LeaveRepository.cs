using EmployeeLeave.Application.Interface;
using EmployeeLeave.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeLeave.Persistence.Repositories
{
    public class LeaveRepository : ILeaveRepository
    {
        private readonly ApplicationDbContext _context;
        public LeaveRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddLeaveAsync(LeaveRequest request)
        {
            await _context.AddAsync(request);
            await _context.SaveChangesAsync();
        }

        public async Task<LeaveRequest> GetLeaveByIdAsync(int id)
        {
            return await _context.LeaveRequests.FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<List<LeaveRequest>> GetLeavesByEmployeeAsync(int employeeId)
        {
            return await _context.LeaveRequests.Where(l => l.EmployeeId == employeeId).ToListAsync();
        }

        public async Task UpdateLeaveAsync(LeaveRequest request)
        {
            _context.LeaveRequests.Update(request);
            await _context.SaveChangesAsync();
        }
    }
}
