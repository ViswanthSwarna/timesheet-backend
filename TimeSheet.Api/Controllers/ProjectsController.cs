using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeSheet.ServiceLayer.models.projects;
using TimeSheet.ServiceLayer.services.projects.interfaces;


[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _service;

    public ProjectsController(IProjectService service)
    {
        _service = service;
    }
    [Authorize(Roles = "Manager")]
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ProjectCreateDto dto)
    {
        var project = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = project.Id }, project);
    }
    [Authorize(Roles = "Manager")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(Guid id, [FromBody] ProjectCreateDto dto)
    {
        if (dto.Id == null || dto.Id != id)
            return BadRequest("ID mismatch");

        return Ok(await _service.UpdateAsync(id, dto));
    }
    [Authorize(Roles = "Manager")]
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        return Ok(await _service.GetByIdAsync(id));
    }
    [Authorize(Roles = "Manager")]
    [HttpGet()]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.GetAllAsync());
    }

    [Authorize(Roles = "Manager")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
    [Authorize(Roles = "Manager")]
    [HttpPatch("{id}/activate")]
    public async Task<IActionResult> Activate(Guid id)
    {
        await _service.SetActiveAsync(id, true);
        return NoContent();
    }
    [Authorize(Roles = "Manager")]
    [HttpPatch("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        await _service.SetActiveAsync(id, false);
        return NoContent();
    }
}
