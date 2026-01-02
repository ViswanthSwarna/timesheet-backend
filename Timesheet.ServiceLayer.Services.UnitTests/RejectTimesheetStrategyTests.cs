using TimeSheet.Constants;
using TimeSheet.ServiceLayer.exceptions;
using TimeSheet.ServiceLayer.models.timesheets;
using TimeSheet.ServiceLayer.services.Timesheet.classes;

namespace Timesheet.ServiceLayer.Services.UnitTests
{
    public class RejectTimesheetStrategyTests
    {
        [Test]
        public void ExecuteAsync_WithoutManagerComment_ShouldThrow()
        {
            var strategy = new RejectTimesheetStrategy();
            var timesheet = new WeeklyTimeSheet();

            Assert.ThrowsAsync<ManagerCommentRequiredException>(() =>
                strategy.ExecuteAsync(timesheet, new TimesheetApprovalRequestDto(null)));
        }

        [Test]
        public async Task ExecuteAsync_WithComment_ShouldRejectTimesheet()
        {
            var strategy = new RejectTimesheetStrategy();
            var timesheet = new WeeklyTimeSheet();

            await strategy.ExecuteAsync(timesheet, new TimesheetApprovalRequestDto("Incorrect hours")
            {
                ManagerComment = "Incorrect hours"
            });

            Assert.That(timesheet.Status, Is.EqualTo(TimesheetStatus.Rejected));
            Assert.That(timesheet.ManagerComment, Is.EqualTo("Incorrect hours"));
        }
    }
}
