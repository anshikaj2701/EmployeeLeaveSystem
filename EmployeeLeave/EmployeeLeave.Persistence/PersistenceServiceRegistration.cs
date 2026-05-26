using EmployeeLeave.Application.Interface;
using EmployeeLeave.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace EmployeeLeave.Persistence
{
    public static class PersistenceServiceRegistration
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options => options
            .UseSqlite(configuration.GetConnectionString("DefaultConnection")));
            
            services.AddScoped<IEmployeeRepository,EmployeeRepository>();
            services.AddScoped<ILeaveRepository,LeaveRepository>();
            return services;
        }
    }
}
