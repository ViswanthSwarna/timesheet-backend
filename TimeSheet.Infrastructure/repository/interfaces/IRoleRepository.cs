using TimeSheet.Domain;

namespace TimeSheet.Infrastructure.repository.interfaces
{
    public interface IRoleRepository : IRepository<Role>
    {
        Task<Guid> GetEmployeeRoleAsync();
        Task<Guid> GetManagerRoleAsync();
    }


}
