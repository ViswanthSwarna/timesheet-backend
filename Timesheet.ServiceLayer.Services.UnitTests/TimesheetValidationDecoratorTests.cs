using Moq;
using NUnit.Framework;
using TimeSheet.Domain;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.exceptions;
using TimeSheet.ServiceLayer.models.timesheets;
using TimeSheet.ServiceLayer.services.Timesheet.classes;
using TimeSheet.ServiceLayer.services.Timesheet.interfaces;

namespace Timesheet.ServiceLayer.Services.UnitTests
{
    public class TimesheetValidationDecoratorTests
    {
        private Mock<ITimesheetService> _inner;
        private Mock<IProjectAssignmentRepository> _assignmentRepo;
        private TimesheetValidationDecorator _decorator;

        [SetUp]
        public void Setup()
        {
            _inner = new Mock<ITimesheetService>();
            _assignmentRepo = new Mock<IProjectAssignmentRepository>();
            _decorator = new TimesheetValidationDecorator(
                _inner.Object,
                _assignmentRepo.Object);
        }

        [Test]
        public void SaveDraftAsync_NegativeHours_ShouldThrow()
        {
            var dto = new TimesheetCreateRequestDto
            {
                Entries = new()
                {
                    new TimesheetEntryDto { Hours = -5 }
                }
            };

            Assert.ThrowsAsync<HoursWorkedLessThanZeroException>(() =>
                _decorator.SaveDraftAsync(Guid.NewGuid(), dto));
        }

        [Test]
        public void SaveDraftAsync_DuplicateProjectAndDate_ShouldThrow()
        {
            var date = DateOnly.FromDateTime(DateTime.Today);

            var dto = new TimesheetCreateRequestDto
            {
                Entries = new()
                {
                    new TimesheetEntryDto { ProjectId = Guid.NewGuid(), WorkDate = date, Hours = 5 },
                    new TimesheetEntryDto { ProjectId = Guid.NewGuid(), WorkDate = date, Hours = 3 }
                }
            };

            Assert.ThrowsAsync<DuplicateProjectEntryException>(() =>
                _decorator.SaveDraftAsync(Guid.NewGuid(), dto));
        }

        [Test]
        public async Task SaveDraftAsync_ValidInput_ShouldCallInnerService()
        {
            var projectId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            _assignmentRepo.Setup(x =>
                x.GetActiveAssignmentAsync(userId, projectId))
                .ReturnsAsync(new ProjectAssignment
                {
                    StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-1)),
                    EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7))
                });

            var dto = new TimesheetCreateRequestDto
            {
                Entries = new()
                {
                    new TimesheetEntryDto()
                    {
                        ProjectId = projectId,
                        WorkDate = DateOnly.FromDateTime(DateTime.Today),
                        Hours = 8
                    }
                }
            };

            await _decorator.SaveDraftAsync(userId, dto);

            _inner.Verify(x => x.SaveDraftAsync(userId, dto), Times.Once);
        }
    }
}
