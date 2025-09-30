using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NewApp.Application.Commands;
using NewApp.Application.Queries;
using NewApp.Core.Entities;

namespace NewAppApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(ISender sender) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> AddEmployeeAsync([FromBody] EmployeeEntity employee)
        {
            var result=await sender.Send(new AddEmployeeCommand (employee));
            return Ok(result);
        }
        [HttpGet("employees")]
        public async Task<IActionResult> GetAllEmployeeAsync()
        {
            var result = await sender.Send(new GetAllEmployeesQuery());
            return Ok(result);
        }
    }
}
