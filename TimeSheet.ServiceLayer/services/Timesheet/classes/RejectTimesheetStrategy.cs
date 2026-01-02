using TimeSheet.Constants;
using TimeSheet.Domain;
using TimeSheet.ServiceLayer.exceptions;
using TimeSheet.ServiceLayer.models.timesheets;
using TimeSheet.ServiceLayer.services.Timesheet.interfaces;

namespace TimeSheet.ServiceLayer.services.Timesheet.classes
{
    public class RejectTimesheetStrategy : ITimesheetActionStrategy
    {
        public Task ExecuteAsync(
            WeeklyTimeSheet timesheet,
            TimesheetApprovalRequestDto? dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.ManagerComment))
                throw new ManagerCommentRequiredException();

            timesheet.Status = TimesheetStatus.Rejected;
            timesheet.ManagerComment = dto.ManagerComment;
            return Task.CompletedTask;
        }
    }

}
