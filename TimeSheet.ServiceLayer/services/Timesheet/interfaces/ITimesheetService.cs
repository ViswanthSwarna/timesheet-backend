using TimeSheet.ServiceLayer.models.timesheets;

namespace TimeSheet.ServiceLayer.services.Timesheet.interfaces
{
    public interface ITimesheetService
    {
        Task ApproveAsync(Guid timesheetId, TimesheetApprovalRequestDto dto);
        Task RejectAsync(Guid timesheetId, TimesheetApprovalRequestDto dto);
        Task<List<TimesheetSubmittedDto>> GetSubmittedTimesheets();
        Task SubmitTimesheetAsync(Guid id);
        Task SaveDraftAsync(Guid userId, TimesheetCreateRequestDto dto);
        Task<WeeklyTimesheetResponseDto?> GetByWeekAsync(Guid userId, DateOnly weekStart);
    }


}
