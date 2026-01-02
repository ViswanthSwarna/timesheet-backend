using TimeSheet.Constants;
using TimeSheet.ServiceLayer.services.Timesheet.classes;

namespace Timesheet.ServiceLayer.Services.UnitTests
{
    public class SubmitTimesheetStrategyTests
    {
        [Test]
        public async Task ExecuteAsync_ShouldSetStatusToSubmitted()
        {
            var strategy = new SubmitTimesheetStrategy();
            var timesheet = new WeeklyTimeSheet();

            await strategy.ExecuteAsync(timesheet);

            Assert.That(timesheet.Status, Is.EqualTo(TimesheetStatus.Submitted));
        }
    }
}
