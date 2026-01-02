using TimeSheet.Domain;

namespace TimeSheet.Infrastructure.repository.interfaces
{
    public interface IUserRepository: IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);

        Task<List<User>?> GetAllEmployeesAsync();
    }

}
