using AutoMapper;
using Moq;
using NUnit.Framework;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.models.employee;
using TimeSheet.ServiceLayer.services.employee;

namespace Timesheet.ServiceLayer.Services.UnitTests
{
    
        [TestFixture]
        public class EmployeeServiceTests
        {
            private Mock<IUserRepository> _userRepoMock = null!;
            private Mock<IMapper> _mapperMock = null!;
            private IEmployeeService _service = null!;

            [SetUp]
            public void Setup()
            {
                _userRepoMock = new Mock<IUserRepository>();
                _mapperMock = new Mock<IMapper>();

                _service = new EmployeeService(
                    _userRepoMock.Object,
                    _mapperMock.Object
                );
            }

            [Test]
            public async Task GetAllEmployeesAsync_ShouldReturnMappedEmployees()
            {
                // Arrange
                var users = new List<User>
            {
                new User { Id = Guid.NewGuid(), Name = "Sai" },
                new User { Id = Guid.NewGuid(), Name = "Mervyn" }
            };

                var expectedDtos = new List<EmployeeResponseDto>
            {
                new EmployeeResponseDto(){Id = "1", Name= "Sai" },
                new EmployeeResponseDto(){Id = "2", Name= "Mervyn" }
            };

                _userRepoMock
                    .Setup(r => r.GetAllEmployeesAsync())
                    .ReturnsAsync(users);

                _mapperMock
                    .Setup(m => m.Map<List<EmployeeResponseDto>>(users))
                    .Returns(expectedDtos);

                // Act
                var result = await _service.GetAllEmployeesAsync();

                // Assert
                Assert.That(result, Is.Not.Null);
                Assert.That(result.Count, Is.EqualTo(2));
                Assert.That(result, Is.EqualTo(expectedDtos));

                _userRepoMock.Verify(r => r.GetAllEmployeesAsync(), Times.Once);
                _mapperMock.Verify(m => m.Map<List<EmployeeResponseDto>>(users), Times.Once);
            }

            [Test]
            public async Task GetAllEmployeesAsync_WhenNoEmployees_ShouldReturnEmptyList()
            {
                // Arrange
                var users = new List<User>();
                var expectedDtos = new List<EmployeeResponseDto>();

                _userRepoMock
                    .Setup(r => r.GetAllEmployeesAsync())
                    .ReturnsAsync(users);

                _mapperMock
                    .Setup(m => m.Map<List<EmployeeResponseDto>>(users))
                    .Returns(expectedDtos);

                // Act
                var result = await _service.GetAllEmployeesAsync();

                // Assert
                Assert.That(result, Is.Not.Null);
                Assert.That(result, Is.Empty);

                _userRepoMock.Verify(r => r.GetAllEmployeesAsync(), Times.Once);
                _mapperMock.Verify(m => m.Map<List<EmployeeResponseDto>>(users), Times.Once);
            }
    }

}