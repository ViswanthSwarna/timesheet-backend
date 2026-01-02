using AutoMapper;
using TimeSheet.Domain;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.exceptions;
using TimeSheet.ServiceLayer.models;
using TimeSheet.ServiceLayer.services.projects.interfaces;

namespace TimeSheet.ServiceLayer.services.projects.classes
{
    public class ProjectAssignmentService : IProjectAssignmentService
    {
        private readonly IProjectAssignmentRepository _projectAssignmentRepository;
        private readonly IMapper _mapper;

        public ProjectAssignmentService(IMapper mapper, IProjectAssignmentRepository projectAssignmentRepository)
        {
            _mapper = mapper;
            _projectAssignmentRepository = projectAssignmentRepository;
        }

        public async Task AssignAsync(ProjectAssignmentRequestDto dto)
        {
            var assignment = await _projectAssignmentRepository.FindAsync(pa => pa.UserId == dto.UserId && pa.ProjectId == dto.ProjectId);
            if (assignment.Any())
                throw new ProjectAlreadyAssignedException("");
            var projectAssignment = _mapper.Map<ProjectAssignment>(dto);
            await _projectAssignmentRepository.AddAsync(projectAssignment);
            await _projectAssignmentRepository.SaveChangesAsync();
        }

        public async Task DeleteAssignmentAsync(Guid Id)
        {
            var assignment = await _projectAssignmentRepository.FindAsync(pa => pa.Id == Id);
            var firstAssignment = assignment.FirstOrDefault();
            if (firstAssignment == null)
                throw new ProjectAssignmentNotFoundException();

            _projectAssignmentRepository.Remove(firstAssignment);
            await _projectAssignmentRepository.SaveChangesAsync();

        }

        public async Task<List<ProjectAssignmentResponseDto>> GetAllAsync()
        {
            var assignments = await _projectAssignmentRepository.GetAll();
            return _mapper.Map<List<ProjectAssignmentResponseDto>>(assignments);

        }

        public async Task<List<ProjectAssignmentResponseDto>> GetProjectsAssignedToEmployee(Guid id)
        {
            var assignments = await _projectAssignmentRepository.GetActiveAssignmentsAsync(id);
            return _mapper.Map<List<ProjectAssignmentResponseDto>>(assignments);

        }
    }

}
