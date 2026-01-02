using TimeSheet.Domain;

namespace TimeSheet.Infrastructure.repository.interfaces
{
    public interface IProjectAssignmentRepository : IRepository<ProjectAssignment>
    {
        Task<List<ProjectAssignment>> GetAll();

        Task<List<ProjectAssignment>> GetActiveAssignmentsAsync(Guid employeeId);

        Task<ProjectAssignment?> GetActiveAssignmentAsync(Guid employeeId, Guid projectId);
    }

}
