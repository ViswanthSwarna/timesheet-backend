using AutoMapper;
using Moq;
using TimeSheet.Infrastructure.Repositories.Reports;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.services.reports;
using TimeSheet.ServiceLayer.models.reports;

namespace Timesheet.ServiceLayer.Services.UnitTests
{

        [TestFixture]
        public class ReportsServiceTests
        {
            private Mock<IReportsRepository> _repositoryMock = null!;
            private Mock<IMapper> _mapperMock = null!;
            private ReportsService _service = null!;

            [SetUp]
            public void Setup()
            {
                _repositoryMock = new Mock<IReportsRepository>();
                _mapperMock = new Mock<IMapper>();

                _service = new ReportsService(
                    _repositoryMock.Object,
                    _mapperMock.Object
                );
            }


            [Test]
            public async Task GetEmployeeSummaryAsync_ReturnsMappedDtos()
            {
                // Arrange
                var from = new DateOnly(2025, 1, 1);
                var to = new DateOnly(2025, 1, 31);

                var repoData = new List<EmployeeHoursAggregation>
            {
                new EmployeeHoursAggregation { EmployeeName = "Sai" }
            };

                var mappedDtos = new List<EmployeeHoursSummaryDto>
            {
                new EmployeeHoursSummaryDto { EmployeeName = "Sai" }
            };

                _repositoryMock
                    .Setup(r => r.GetEmployeeSummaryAsync(from, to))
                    .ReturnsAsync(repoData);

                _mapperMock
                    .Setup(m => m.Map<List<EmployeeHoursSummaryDto>>(repoData))
                    .Returns(mappedDtos);

                // Act
                var result = await _service.GetEmployeeSummaryAsync(from, to);

                // Assert
                Assert.That(result, Is.EqualTo(mappedDtos));

                _repositoryMock.Verify(
                    r => r.GetEmployeeSummaryAsync(from, to),
                    Times.Once);

                _mapperMock.Verify(
                    m => m.Map<List<EmployeeHoursSummaryDto>>(repoData),
                    Times.Once);
            }


            [Test]
            public async Task GetProjectSummaryAsync_ReturnsMappedDtos()
            {
                // Arrange
                var from = new DateOnly(2025, 1, 1);
                var to = new DateOnly(2025, 1, 31);

                var repoData = new List<ProjectHoursAggregation>();
                var mappedDtos = new List<ProjectWiseHoursSummaryDto>();

                _repositoryMock
                    .Setup(r => r.GetProjectSummaryAsync(from, to))
                    .ReturnsAsync(repoData);

                _mapperMock
                    .Setup(m => m.Map<List<ProjectWiseHoursSummaryDto>>(repoData))
                    .Returns(mappedDtos);

                // Act
                var result = await _service.GetProjectSummaryAsync(from, to);

                // Assert
                Assert.That(result, Is.EqualTo(mappedDtos));
            }


            [Test]
            public async Task GetBillableSummaryAsync_CalculatesPercentagesCorrectly()
            {
                // Arrange
                var from = new DateOnly(2025, 1, 1);
                var to = new DateOnly(2025, 1, 31);

                var agg = new BillableAggregation
                {
                    BillableHours = 60,
                    NonBillableHours = 40
                };

                _repositoryMock
                    .Setup(r => r.GetBillableSummaryAsync(from, to))
                    .ReturnsAsync(agg);

                // Act
                var result = await _service.GetBillableSummaryAsync(from, to);

                // Assert
                Assert.That(result.TotalHours, Is.EqualTo(100));
                Assert.That(result.BillablePercentage, Is.EqualTo(60));
                Assert.That(result.NonBillablePercentage, Is.EqualTo(40));
            }

            [Test]
            public async Task GetBillableSummaryAsync_WhenNullAggregation_ReturnsZeros()
            {
                // Arrange
                var from = new DateOnly(2025, 1, 1);
                var to = new DateOnly(2025, 1, 31);

                _repositoryMock
                    .Setup(r => r.GetBillableSummaryAsync(from, to))
                    .ReturnsAsync((BillableAggregation?)null);

                // Act
                var result = await _service.GetBillableSummaryAsync(from, to);

                // Assert
                Assert.That(result.TotalHours, Is.EqualTo(0));
                Assert.That(result.BillablePercentage, Is.EqualTo(0));
                Assert.That(result.NonBillablePercentage, Is.EqualTo(0));
            }

        }
    

}