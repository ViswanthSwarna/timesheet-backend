using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TimeSheet.ServiceLayer.services.employee;

[ApiController]
[Route("api/employee")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [Authorize(Roles = "Manager")]
    [HttpGet()]
    public async Task<IActionResult> Get()
    {
        var result = await _employeeService.GetAllEmployeesAsync();
        return Ok(result);
    }

    
}
