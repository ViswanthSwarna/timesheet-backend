using TimeSheet.Domain;

namespace TimeSheet.Infrastructure.repository.interfaces
{
    public interface IUserRoleRepository: IRepository<UserRole>
    {
        Task<List<UserRole>> GetRolesByUserIdAsync(Guid userId);
    }
}
