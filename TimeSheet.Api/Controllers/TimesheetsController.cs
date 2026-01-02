using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TimeSheet.ServiceLayer.models.timesheets;
using TimeSheet.ServiceLayer.services.Timesheet.interfaces;

[ApiController]
[Route("api/timesheets")]
public class TimesheetsController : ControllerBase
{
    private readonly ITimesheetService _service;

    public TimesheetsController(ITimesheetService service)
    {
        _service = service;
    }

    [Authorize(Roles = "Employee")]
    [HttpPost("submit/{id}")]
    public async Task<IActionResult> Submit(Guid id)
    {
        await _service.SubmitTimesheetAsync(id);
        return Ok();
    }

    [Authorize(Roles = "Employee")]
    [HttpPost("save")]
    public async Task<IActionResult> Save(TimesheetCreateRequestDto dto)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await _service.SaveDraftAsync(userId, dto);
        return Ok();
    }

    [Authorize(Roles = "Employee")]
    [HttpGet("{weekStart}")]
    public async Task<IActionResult> GetByWeek(string weekStart)
    {
        if (!DateOnly.TryParse(weekStart.Substring(0,10), out var date))
            return BadRequest("Invalid weekStart date");

        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var result = await _service.GetByWeekAsync(userId, date);

        return Ok(result);
    }

    [Authorize(Roles = "Manager")]
    [HttpGet("submitted")]
    public async Task<IActionResult> GetSumittedTimesheets()
    {
        return Ok(await _service.GetSubmittedTimesheets());
    }

    [Authorize(Roles = "Manager")]
    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(Guid id, TimesheetApprovalRequestDto dto)
    {
        await _service.ApproveAsync(id, dto);
        return Ok();
    }

    [Authorize(Roles = "Manager")]
    [HttpPost("{id}/reject")]
    public async Task<IActionResult> Reject(Guid id, TimesheetApprovalRequestDto dto)
    {
        await _service.RejectAsync(id, dto);
        return Ok();
    }
}
