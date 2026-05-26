using EmployeeLeave.Application.DTOs;
using EmployeeLeave.Application.Interface;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeLeave.Infrastructure.Mail
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService>_logger;
        public EmailService(ILogger<EmailService> logger)
        {
            _logger= logger;
        }

        public async Task<bool> SendEmail(Email email)
        {
            _logger.LogInformation("To:{To}", email.To);
            _logger.LogInformation("Subject:{Subject}", email.Subject);
            _logger.LogInformation("Body:{Body}", email.Body);
            return await Task.FromResult(true);
        }
    }
}
