using TimeSheet.Domain;
using TimeSheet.ServiceLayer.models.authentication;

namespace TimeSheet.ServiceLayer.services.Authentication.interfaces
{
    public interface IUserRegistrationHandler
    {
        Task<Guid> AssignRoleAsync(User user);
    }
}
