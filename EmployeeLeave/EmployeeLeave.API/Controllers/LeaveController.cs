using EmployeeLeave.Application.Features.Leaves.Commands.ApplyLeave;
using EmployeeLeave.Application.Features.Leaves.Commands.ApproveLeave;
using EmployeeLeave.Application.Features.Leaves.Commands.RejectLeave;
using EmployeeLeave.Application.Features.Leaves.Queries.GetLeaveById;
using EmployeeLeave.Application.Features.Leaves.Queries.GetLeavesByEmployee;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeave.API.Controllers
{
    [ApiController]
    [Route("api/LeaveController")]
    public class LeaveController : ControllerBase
    {
        private readonly IMediator _mediator;
        public LeaveController(IMediator mediator)
        {
            _mediator = mediator;
        }
        ///<summary>
        ///Get leave by Id
        ///</summary>
        ///<remarks>
        ///This API returns an Leave based on Id.
        ///</remarks>
        ///<returns>Leave DTO</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetLeaveByIdQuery { Id = id });
            return Ok(result);
        }
        ///<summary>
        ///Get Leave by Employee
        ///</summary>
        ///<remarks>
        ///This API returns a leave based on employee 
        ///</remarks>
        ///<returns>Leave DTO</returns>
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployee(int employeeId) {
            var result = await _mediator.Send(new GetLeavesByEmployeeQuery { EmployeeId = employeeId });
            return Ok(result);
        }

        ///<summary>
        ///Create new Leave
        ///</summary>
        ///<remarks>
        ///This API Creates new Leave in the system
        ///</remarks>
        ///<returns>nil</returns>
        [HttpPost]
        public async Task<IActionResult> Apply(ApplyLeaveCommand command) {
            var id = await _mediator.Send(command);
            return Ok(id);
        }
        ///<summary>
        ///Approve Leave
        ///</summary>
        ///<remarks>
        ///This API is used to approve employee leave
        ///</remarks>
        ///<returns>boolean</returns>
        [HttpPut("approve")]
        public async Task<IActionResult> Approve(ApproveLeaveCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }


        ///<summary>
        ///Reject Leave
        ///</summary>
        ///<remarks>
        ///This API is used to reject employee leave
        ///</remarks>
        ///<returns>boolean</returns>
        [HttpPut("reject")]
        public async Task<IActionResult> Reject(RejectLeaveCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

    }
}
