using TimeSheet.ServiceLayer.models.authentication;

namespace TimeSheet.ServiceLayer.services.Authentication.interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(SignUpRequestDto dto);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
    }

}
