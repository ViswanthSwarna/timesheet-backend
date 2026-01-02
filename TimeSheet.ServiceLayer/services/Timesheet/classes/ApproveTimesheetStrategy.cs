using TimeSheet.Constants;
using TimeSheet.Domain;
using TimeSheet.ServiceLayer.models.timesheets;
using TimeSheet.ServiceLayer.services.Timesheet.interfaces;

namespace TimeSheet.ServiceLayer.services.Timesheet.classes
{
    public class ApproveTimesheetStrategy : ITimesheetActionStrategy
    {
        public Task ExecuteAsync(
            WeeklyTimeSheet timesheet,
            TimesheetApprovalRequestDto? dto)
        {
            timesheet.Status = TimesheetStatus.Approved;
            timesheet.ManagerComment = dto?.ManagerComment;
            return Task.CompletedTask;
        }
    }


}
