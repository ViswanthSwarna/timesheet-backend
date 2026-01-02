using NUnit.Framework;
using TimeSheet.Constants;
using TimeSheet.Domain;
using TimeSheet.ServiceLayer.models.timesheets;
using TimeSheet.ServiceLayer.services.Timesheet.classes;

namespace Timesheet.ServiceLayer.Services.UnitTests
{
    public class ApproveTimesheetStrategyTests
    {
        [Test]
        public async Task ExecuteAsync_ShouldApproveTimesheet_AndSetManagerComment()
        {
            var strategy = new ApproveTimesheetStrategy();
            var timesheet = new WeeklyTimeSheet();

            var dto = new TimesheetApprovalRequestDto("Approved");

            await strategy.ExecuteAsync(timesheet, dto);

            Assert.That(timesheet.Status, Is.EqualTo(TimesheetStatus.Approved));
            Assert.That(timesheet.ManagerComment, Is.EqualTo("Approved"));
        }
    }
}
