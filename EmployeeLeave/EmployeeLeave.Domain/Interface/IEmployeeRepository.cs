using EmployeeLeave.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeLeave.Domain.Interface
{
    internal interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        Task<Employee> GetEmployeeByIdAsync(int id);
        Task AddEmployeeAsync(Employee employee);
    }
}
