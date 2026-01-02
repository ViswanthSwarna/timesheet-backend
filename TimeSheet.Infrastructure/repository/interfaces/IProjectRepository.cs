using TimeSheet.Domain;

namespace TimeSheet.Infrastructure.repository.interfaces
{
    public interface IProjectRepository : IRepository<Project>
    {
        Task<List<Project>> GetAllActiveAsync();

        Task<List<Project>> GetAssignedProjectsAsync(Guid id);
    }

}
