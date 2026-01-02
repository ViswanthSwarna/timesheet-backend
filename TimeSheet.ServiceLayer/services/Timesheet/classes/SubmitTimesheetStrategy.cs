using System;
using System.Collections.Generic;
using TimeSheet.Constants;
using TimeSheet.Domain;
using TimeSheet.ServiceLayer.models.timesheets;
using TimeSheet.ServiceLayer.services.Timesheet.interfaces;

namespace TimeSheet.ServiceLayer.services.Timesheet.classes
{
    public class SubmitTimesheetStrategy : ITimesheetActionStrategy
    {
        public Task ExecuteAsync(
            WeeklyTimeSheet timesheet,
            TimesheetApprovalRequestDto? dto = null)
        {
          
            timesheet.Status = TimesheetStatus.Submitted;
            return Task.CompletedTask;
        }
    }

}
