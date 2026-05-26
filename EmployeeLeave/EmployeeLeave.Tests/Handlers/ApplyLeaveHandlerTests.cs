using AutoMapper;
using EmployeeLeave.Application.DTOs;
using EmployeeLeave.Application.Features.Leaves.Commands.ApplyLeave;
using EmployeeLeave.Application.Interface;
using EmployeeLeave.Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeLeave.Tests.Handlers
{
    public class ApplyLeaveHandlerTests
    {
        private readonly Mock<ILeaveRepository> _leaveRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IEmailService> _emailServiceMock;

        public ApplyLeaveHandlerTests()
        {
            _leaveRepositoryMock=new Mock<ILeaveRepository>();
            _mapperMock = new Mock<IMapper>();
            _emailServiceMock= new Mock<IEmailService>();
        }
        [Fact]
        public async Task Handle_ShouldCreateLeave_AndReturnId()
        {
            var command = new ApplyLeaveCommand
            {
                EmployeeId = 1,
               FromDate=DateOnly.FromDateTime(DateTime.Now),
               ToDate=DateOnly.FromDateTime(DateTime.Now.AddDays(1)),
                Reason = "Vacation"
            };
            var leave = new LeaveRequest
            {
                Id = 1
            };
            _mapperMock.Setup(m => m.Map<LeaveRequest>(command)).Returns(leave);
            _leaveRepositoryMock.Setup(r=>r.AddLeaveAsync(leave)).Returns(Task.CompletedTask);
            _emailServiceMock.Setup(e => e.SendEmail(It.IsAny<Email>())).ReturnsAsync(true);

            var handler=new ApplyLeaveHandler(null, _emailServiceMock.Object, _leaveRepositoryMock.Object,
                _mapperMock.Object);

            var result = await handler.Handle(command, CancellationToken.None);
            Assert.Equal(1, result);
        }
    }
}
