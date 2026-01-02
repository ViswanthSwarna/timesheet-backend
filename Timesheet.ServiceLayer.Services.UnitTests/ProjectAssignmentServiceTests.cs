using AutoMapper;
using Moq;
using TimeSheet.Domain;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.exceptions;
using TimeSheet.ServiceLayer.models;
using TimeSheet.ServiceLayer.services.projects.classes;
using TimeSheet.ServiceLayer.services.projects.interfaces;

namespace Timesheet.ServiceLayer.Services.UnitTests
{

namespace TimeSheet.Tests.ServiceLayer.projects
    {
        [TestFixture]
        public class ProjectAssignmentServiceTests
        {
            private Mock<IProjectAssignmentRepository> _repoMock;
            private Mock<IMapper> _mapperMock;
            private IProjectAssignmentService _service;

            [SetUp]
            public void Setup()
            {
                _repoMock = new Mock<IProjectAssignmentRepository>();
                _mapperMock = new Mock<IMapper>();

                _service = new ProjectAssignmentService(
                    _mapperMock.Object,
                    _repoMock.Object
                );
            }


            [Test]
            public async Task AssignAsync_WhenAssignmentExists_ShouldThrowProjectAlreadyAssignedException()
            {
                var dto = new ProjectAssignmentRequestDto
                {
                    UserId = Guid.NewGuid(),
                    ProjectId = Guid.NewGuid()
                };

                _repoMock
                    .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<ProjectAssignment, bool>>>()))
                    .ReturnsAsync(new List<ProjectAssignment>
                    {
                    new ProjectAssignment()
                    });

                Assert.ThrowsAsync<ProjectAlreadyAssignedException>(
                    () => _service.AssignAsync(dto)
                );
            }

            [Test]
            public async Task AssignAsync_WhenNoExistingAssignment_ShouldAddAndSave()
            {
                var dto = new ProjectAssignmentRequestDto
                {
                    UserId = Guid.NewGuid(),
                    ProjectId = Guid.NewGuid()
                };

                var entity = new ProjectAssignment
                {
                    UserId = dto.UserId,
                    ProjectId = dto.ProjectId
                };

                _repoMock
                    .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<ProjectAssignment, bool>>>()))
                    .ReturnsAsync(new List<ProjectAssignment>());

                _mapperMock
                    .Setup(m => m.Map<ProjectAssignment>(dto))
                    .Returns(entity);

                await _service.AssignAsync(dto);

                _repoMock.Verify(r => r.AddAsync(entity), Times.Once);
                _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
            }



            [Test]
            public async Task DeleteAssignmentAsync_WhenNotFound_ShouldThrowProjectAssignmentNotFoundException()
            {
                _repoMock
                    .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<ProjectAssignment, bool>>>()))
                    .ReturnsAsync(new List<ProjectAssignment>());

                Assert.ThrowsAsync<ProjectAssignmentNotFoundException>(
                    () => _service.DeleteAssignmentAsync(Guid.NewGuid())
                );
            }

            [Test]
            public async Task DeleteAssignmentAsync_WhenFound_ShouldRemoveAndSave()
            {
                var assignment = new ProjectAssignment
                {
                    Id = Guid.NewGuid()
                };

                _repoMock
                    .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<ProjectAssignment, bool>>>()))
                    .ReturnsAsync(new List<ProjectAssignment> { assignment });

                await _service.DeleteAssignmentAsync(assignment.Id);

                _repoMock.Verify(r => r.Remove(assignment), Times.Once);
                _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
            }



            [Test]
            public async Task GetAllAsync_ShouldReturnMappedDtos()
            {
                var assignments = new List<ProjectAssignment>
            {
                new ProjectAssignment()
            };

                var dtos = new List<ProjectAssignmentResponseDto>
            {
                new ProjectAssignmentResponseDto()
            };

                _repoMock.Setup(r => r.GetAll()).ReturnsAsync(assignments);
                _mapperMock
                    .Setup(m => m.Map<List<ProjectAssignmentResponseDto>>(assignments))
                    .Returns(dtos);

                var result = await _service.GetAllAsync();

                Assert.That(result, Is.EqualTo(dtos));
            }


            [Test]
            public async Task GetProjectsAssignedToEmployee_ShouldReturnMappedDtos()
            {
                var userId = Guid.NewGuid();

                var assignments = new List<ProjectAssignment>
            {
                new ProjectAssignment { UserId = userId }
            };

                var dtos = new List<ProjectAssignmentResponseDto>
            {
                new ProjectAssignmentResponseDto()
            };

                _repoMock
                    .Setup(r => r.GetActiveAssignmentsAsync(userId))
                    .ReturnsAsync(assignments);

                _mapperMock
                    .Setup(m => m.Map<List<ProjectAssignmentResponseDto>>(assignments))
                    .Returns(dtos);

                var result = await _service.GetProjectsAssignedToEmployee(userId);

                Assert.That(result, Is.EqualTo(dtos));
            }

        }
    }



}