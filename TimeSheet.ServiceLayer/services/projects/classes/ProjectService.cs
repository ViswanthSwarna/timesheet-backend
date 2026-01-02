using AutoMapper;
using TimeSheet.Domain;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.exceptions;
using TimeSheet.ServiceLayer.models;
using TimeSheet.ServiceLayer.models.projects;
using TimeSheet.ServiceLayer.services.projects.interfaces;

namespace TimeSheet.ServiceLayer.services.projects.classes
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IMapper _mapper;


        public ProjectService(IMapper mapper, IProjectRepository projectRepository)
        {
            _mapper = mapper;
            _projectRepository = projectRepository;
        }

        public async Task<ProjectCreateDto> GetByIdAsync(Guid id)
        {
            var project = await _projectRepository.GetByIdAsync(id);
            return _mapper.Map<ProjectCreateDto>(project);

        }

        public async Task<List<ProjectCreateDto>> GetAllAsync()
        {
            var project = await _projectRepository.GetAllAsync();
            return _mapper.Map<List<ProjectCreateDto>>(project);
        }

        public async Task<List<ProjectCreateDto>> GetAllActiveAsync()
        {
            var project = await _projectRepository.GetAllAsync();
            return _mapper.Map<List<ProjectCreateDto>>(project);
        }

        public async Task<List<ProjectCreateDto>> GetAssignedProjectsAsync(Guid id)
        {
            var project = await _projectRepository.GetAssignedProjectsAsync(id);
            return _mapper.Map<List<ProjectCreateDto>>(project);
        }

        public async Task<ProjectCreateDto> CreateAsync(ProjectCreateDto dto)
        {
            var existing = await _projectRepository.FindAsync(p => p.ProjectCode == dto.ProjectCode);
            if (existing.Any()) throw new ProjectCodeAlreadyExistsException(dto.ProjectCode);
            var project = await _projectRepository.AddAsync(_mapper.Map<Project>(dto));
            await _projectRepository.SaveChangesAsync();
            return _mapper.Map<ProjectCreateDto>(project);
        }

        public async Task<ProjectCreateDto> UpdateAsync(Guid id, ProjectCreateDto dto)
        {
            var pc = await _projectRepository.GetByIdAsync(id)
         ?? throw new ProjectCodeNotFoundException(dto.ProjectCode);

            _mapper.Map(dto, pc);

            _projectRepository.Update(pc);
            await _projectRepository.SaveChangesAsync();
            return _mapper.Map<ProjectCreateDto>(pc);
        }

        public async Task DeleteAsync(Guid id)
        {
            var pc = await _projectRepository.GetByIdAsync(id) ?? throw new ProjectCodeNotFoundException("");

            _projectRepository.Remove(pc);
            await _projectRepository.SaveChangesAsync();

        }

        public async Task SetActiveAsync(Guid id, bool isActive)
        {
            var pc = await _projectRepository.GetByIdAsync(id) ?? throw new ProjectCodeNotFoundException("");

            pc.IsActive = isActive;
            _projectRepository.Update(pc);
            await _projectRepository.SaveChangesAsync();
        }
    }


}
