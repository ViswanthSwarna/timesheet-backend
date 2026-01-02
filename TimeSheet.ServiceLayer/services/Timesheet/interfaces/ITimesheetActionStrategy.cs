using TimeSheet.Domain;
using TimeSheet.ServiceLayer.models.timesheets;

namespace TimeSheet.ServiceLayer.services.Timesheet.interfaces
{
    public interface ITimesheetActionStrategy
    {
        Task ExecuteAsync(
            WeeklyTimeSheet timesheet,
            TimesheetApprovalRequestDto? dto = null
        );
    }

}
