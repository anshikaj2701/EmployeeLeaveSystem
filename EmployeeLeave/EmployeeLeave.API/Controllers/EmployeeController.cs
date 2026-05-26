using EmployeeLeave.Application.Features.Employees.Commands.CreateEmployee;
using EmployeeLeave.Application.Features.Employees.Commands.DeleteEmployee;
using EmployeeLeave.Application.Features.Employees.Commands.UpdateEmployee;
using EmployeeLeave.Application.Features.Employees.Queries.GetAllEmployees;
using EmployeeLeave.Application.Features.Employees.Queries.GetEmployeesById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeave.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EmployeeController(IMediator mediator) {
            _mediator = mediator;

        }
        ///<summary>
        ///Get All Employees
        ///</summary>
        ///<remarks>
        ///This API returns a list of All employees in the system.
        ///</remarks>
        ///<returns>List of employees</returns>

        [HttpGet]
        public async Task<IActionResult> GetAll() {
            var result = await _mediator.Send(new GetAllEmployeesQuery());
            return Ok(result);
        }


        ///<summary>
        ///Get Employee by Id
        ///</summary>
        ///<remarks>
        ///This API returns an employee based on Id.
        ///</remarks>
        ///<returns>Employee DTO</returns>

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) {
            var result = await _mediator.Send(new GetEmployeesByIdQuery{Id = id});
            return Ok(result);
        }
        ///<summary>
        ///Create new Employee
        ///</summary>
        ///<remarks>
        ///This API Creates a new Employee in the system
        ///</remarks>
        ///<returns>nil</returns>

        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeCommand command) {
            var id = await _mediator.Send(command);
            return Ok(id);
        }

        ///<summary>
        ///Updates details of an employee 
        ///</summary>
        ///<remarks>
        ///This API Updates details of an employee based on provided input
        ///</remarks>
        ///<returns>boolean</returns>

        [HttpPut]
        public async Task<IActionResult> Update(UpdateEmployeeCommand command) {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        ///<summary>
        ///Delete a employee by id
        ///</summary>
        ///<remarks>
        ///This API deletes an employee from system using employee id.
        ///</remarks>
        ///<returns>boolean</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result=await _mediator.Send(new DeleteEmployeeCommand{Id = id});
            return Ok(result);
        }

    }
}
