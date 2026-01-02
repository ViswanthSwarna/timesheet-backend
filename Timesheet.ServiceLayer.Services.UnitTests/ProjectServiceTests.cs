using AutoMapper;
using TimeSheet.Domain;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.exceptions;
using TimeSheet.ServiceLayer.models.projects;
using TimeSheet.ServiceLayer.services.projects.classes;
using Moq;
using System.Linq.Expressions;
using TimeSheet.ServiceLayer.services.projects.interfaces;


namespace Timesheet.ServiceLayer.Services.UnitTests
{
    
        [TestFixture]
        public class ProjectServiceTests
        {
            private Mock<IProjectRepository> _repoMock;
            private Mock<IMapper> _mapperMock;
            private IProjectService _service;

            [SetUp]
            public void Setup()
            {
                _repoMock = new Mock<IProjectRepository>();
                _mapperMock = new Mock<IMapper>();

                _service = new ProjectService(
                    _mapperMock.Object,
                    _repoMock.Object
                );
            }

            [Test]
            public async Task GetByIdAsync_ShouldReturnMappedDto()
            {
                var id = Guid.NewGuid();
                var project = new Project { Id = id };
                var dto = new ProjectCreateDto();

                _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(project);
                _mapperMock.Setup(m => m.Map<ProjectCreateDto>(project)).Returns(dto);

                var result = await _service.GetByIdAsync(id);

                Assert.That(result, Is.EqualTo(dto));
            }


            [Test]
            public async Task GetAllAsync_ShouldReturnMappedDtos()
            {
                var projects = new List<Project> { new Project() };
                var dtos = new List<ProjectCreateDto> { new ProjectCreateDto() };

                _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(projects);
                _mapperMock.Setup(m => m.Map<List<ProjectCreateDto>>(projects)).Returns(dtos);

                var result = await _service.GetAllAsync();

                Assert.That(result, Is.EqualTo(dtos));
            }


            [Test]
            public async Task GetAssignedProjectsAsync_ShouldReturnMappedDtos()
            {
                var userId = Guid.NewGuid();
                var projects = new List<Project> { new Project() };
                var dtos = new List<ProjectCreateDto> { new ProjectCreateDto() };

                _repoMock
                    .Setup(r => r.GetAssignedProjectsAsync(userId))
                    .ReturnsAsync(projects);

                _mapperMock
                    .Setup(m => m.Map<List<ProjectCreateDto>>(projects))
                    .Returns(dtos);

                var result = await _service.GetAssignedProjectsAsync(userId);

                Assert.That(result, Is.EqualTo(dtos));
            }


            [Test]
            public async Task CreateAsync_WhenProjectCodeExists_ShouldThrowException()
            {
                var dto = new ProjectCreateDto { ProjectCode = "P001" };

                _repoMock
                    .Setup(r => r.FindAsync(It.IsAny<Expression<Func<Project, bool>>>()))
                    .ReturnsAsync(new List<Project> { new Project() });

                Assert.ThrowsAsync<ProjectCodeAlreadyExistsException>(
                    () => _service.CreateAsync(dto)
                );
            }

            [Test]
            public async Task CreateAsync_WhenValid_ShouldAddSaveAndReturnDto()
            {
                var dto = new ProjectCreateDto { ProjectCode = "P001" };
                var project = new Project { ProjectCode = "P001" };
                var resultDto = new ProjectCreateDto { ProjectCode = "P001" };

                _repoMock
                    .Setup(r => r.FindAsync(It.IsAny<Expression<Func<Project, bool>>>()))
                    .ReturnsAsync(new List<Project>());

                _mapperMock.Setup(m => m.Map<Project>(dto)).Returns(project);
                _repoMock.Setup(r => r.AddAsync(project)).ReturnsAsync(project);
                _mapperMock.Setup(m => m.Map<ProjectCreateDto>(project)).Returns(resultDto);

                var result = await _service.CreateAsync(dto);

                _repoMock.Verify(r => r.AddAsync(project), Times.Once);
                _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
                Assert.That(result, Is.EqualTo(resultDto));
            }


            [Test]
            public async Task UpdateAsync_WhenProjectNotFound_ShouldThrowException()
            {
                var id = Guid.NewGuid();
                var dto = new ProjectCreateDto { ProjectCode = "P001" };

                _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Project?)null);

                Assert.ThrowsAsync<ProjectCodeNotFoundException>(
                    () => _service.UpdateAsync(id, dto)
                );
            }

            [Test]
            public async Task UpdateAsync_WhenFound_ShouldUpdateSaveAndReturnDto()
            {
                var id = Guid.NewGuid();
                var dto = new ProjectCreateDto { ProjectCode = "P001" };
                var project = new Project { Id = id };
                var resultDto = new ProjectCreateDto();

                _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(project);
                _mapperMock.Setup(m => m.Map(dto, project));
                _mapperMock.Setup(m => m.Map<ProjectCreateDto>(project)).Returns(resultDto);

                var result = await _service.UpdateAsync(id, dto);

                _repoMock.Verify(r => r.Update(project), Times.Once);
                _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
                Assert.That(result, Is.EqualTo(resultDto));
            }


            [Test]
            public async Task DeleteAsync_WhenNotFound_ShouldThrowException()
            {
                _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                    .ReturnsAsync((Project?)null);

                Assert.ThrowsAsync<ProjectCodeNotFoundException>(
                    () => _service.DeleteAsync(Guid.NewGuid())
                );
            }

            [Test]
            public async Task DeleteAsync_WhenFound_ShouldRemoveAndSave()
            {
                var project = new Project { Id = Guid.NewGuid() };

                _repoMock.Setup(r => r.GetByIdAsync(project.Id)).ReturnsAsync(project);

                await _service.DeleteAsync(project.Id);

                _repoMock.Verify(r => r.Remove(project), Times.Once);
                _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
            }


            [Test]
            public async Task SetActiveAsync_WhenNotFound_ShouldThrowException()
            {
                _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                    .ReturnsAsync((Project?)null);

                Assert.ThrowsAsync<ProjectCodeNotFoundException>(
                    () => _service.SetActiveAsync(Guid.NewGuid(), true)
                );
            }

            [Test]
            public async Task SetActiveAsync_WhenFound_ShouldUpdateStatusAndSave()
            {
                var project = new Project { Id = Guid.NewGuid(), IsActive = false };

                _repoMock.Setup(r => r.GetByIdAsync(project.Id)).ReturnsAsync(project);

                await _service.SetActiveAsync(project.Id, true);

                Assert.That(project.IsActive, Is.True);
                _repoMock.Verify(r => r.Update(project), Times.Once);
                _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
            }

        }
    }


