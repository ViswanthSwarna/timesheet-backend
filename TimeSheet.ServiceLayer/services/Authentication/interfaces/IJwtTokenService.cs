using TimeSheet.Domain;

namespace TimeSheet.ServiceLayer.services.Authentication.interfaces
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user, List<string> roles);
    }
}