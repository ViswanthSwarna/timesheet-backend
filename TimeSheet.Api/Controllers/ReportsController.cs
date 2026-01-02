using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeSheet.ServiceLayer.exceptions;
using TimeSheet.ServiceLayer.services.reports;

[Authorize(Roles = "Manager")]
[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IReportsService _reportsService;

    public ReportsController(IReportsService reportsService)
    {
        _reportsService = reportsService;
    }

    
    [HttpGet("employee-hours")]
    public async Task<IActionResult> GetEmployeeHours([FromQuery] DateOnly fromDate,
    [FromQuery] DateOnly toDate)
    {
        if (fromDate > toDate)
        {
            throw new InvalidDateRangeException();
        }
        var result = await _reportsService.GetEmployeeSummaryAsync(fromDate,toDate);
        return Ok(result);
    }

    [HttpGet("project-hours")]
    public async Task<IActionResult> GetProjectHours([FromQuery] DateOnly fromDate,
    [FromQuery] DateOnly toDate)
    {
        if (fromDate > toDate)
        {
            throw new InvalidDateRangeException();
        }
        var result = await _reportsService.GetProjectSummaryAsync(fromDate, toDate);
        return Ok(result);
    }

    [HttpGet("billable-summary")]
    public async Task<IActionResult> GetBillableSummary([FromQuery] DateOnly fromDate,
    [FromQuery] DateOnly toDate)
    {
        if (fromDate > toDate)
        {
            throw new InvalidDateRangeException();
        }
        var result = await _reportsService.GetBillableSummaryAsync(fromDate, toDate);
        return Ok(result);
    }

}
