using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TimeSheet.Constants;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.exceptions;
using TimeSheet.ServiceLayer.models.timesheets;
using TimeSheet.ServiceLayer.services.Timesheet.classes;

namespace Timesheet.ServiceLayer.Services.UnitTests
{
    public class TimesheetServiceTests
    {
        private Mock<IWeeklyTimesheetRepository> _weeklyRepo;
        private Mock<ITimesheetEntryRepository> _entryRepo;
        private Mock<IMapper> _mapper;
        private ServiceProvider _provider;
        private TimesheetService _service;

        [SetUp]
        public void Setup()
        {
            _weeklyRepo = new Mock<IWeeklyTimesheetRepository>();
            _entryRepo = new Mock<ITimesheetEntryRepository>();
            _mapper = new Mock<IMapper>();

            var services = new ServiceCollection();
            services.AddTransient<SubmitTimesheetStrategy>();
            services.AddTransient<ApproveTimesheetStrategy>();
            services.AddTransient<RejectTimesheetStrategy>();
            _provider = services.BuildServiceProvider();

            _service = new TimesheetService(
                _provider,
                _weeklyRepo.Object,
                _entryRepo.Object,
                _mapper.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _provider.Dispose();
        }

        [Test]
        public void SubmitTimesheetAsync_WhenTimesheetNotFound_ShouldThrow()
        {
            _weeklyRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((WeeklyTimeSheet?)null);

            Assert.ThrowsAsync<TimesheetNotFoundException>(() =>
                _service.SubmitTimesheetAsync(Guid.NewGuid()));
        }

        [Test]
        public async Task SubmitTimesheetAsync_ShouldUpdateStatus()
        {
            var ts = new WeeklyTimeSheet();

            _weeklyRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(ts);

            await _service.SubmitTimesheetAsync(Guid.NewGuid());

            Assert.That(ts.Status, Is.EqualTo(TimesheetStatus.Submitted));
            _weeklyRepo.Verify(x => x.Update(ts), Times.Once);
            _weeklyRepo.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task ApproveAsync_ShouldApproveTimesheet()
        {
            var ts = new WeeklyTimeSheet();

            _weeklyRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(ts);

            await _service.ApproveAsync(Guid.NewGuid(),
                new TimesheetApprovalRequestDto("OK") { ManagerComment = "OK" });

            Assert.That(ts.Status, Is.EqualTo(TimesheetStatus.Approved));
        }
    }
}
