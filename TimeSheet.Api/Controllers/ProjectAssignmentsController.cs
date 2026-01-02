using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TimeSheet.ServiceLayer.models;
using TimeSheet.ServiceLayer.services.projects.interfaces;


[ApiController]
[Route("api/project-assignments")]
public class ProjectAssignmentsController : ControllerBase
{
    private readonly IProjectAssignmentService _service;

    public ProjectAssignmentsController(IProjectAssignmentService service)
    {
        _service = service;
    }

    [Authorize(Roles = "Manager")]
    [HttpPost()]
    public async Task<IActionResult> Post(ProjectAssignmentRequestDto dto)
    {
        await _service.AssignAsync(dto);
        return Ok();
    }

    [Authorize(Roles = "Manager")]
    [HttpGet()]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.GetAllAsync());
    }

    [Authorize(Roles = "Manager")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid Id)
    {
        await _service.DeleteAssignmentAsync(Id);
        return Ok();
    }

    [Authorize(Roles = "Employee")]
    [HttpGet("employee")]
    public async Task<IActionResult> GetProjectsByEmployee()
    {
        var employeeId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _service.GetProjectsAssignedToEmployee(employeeId);
        return Ok(result);
    }
}
