using EmployeeLeave.Application.DTOs;
using EmployeeLeave.Application.Interface;
using EmployeeLeave.Infrastructure.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeLeave.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddScoped<IEmailService, EmailService>();

            //services.AddTransient<IEmailService, EmailService>();
            return services;
        }

    }
}
