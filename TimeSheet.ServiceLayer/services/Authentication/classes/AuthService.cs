using AutoMapper;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.exceptions;
using TimeSheet.ServiceLayer.models.authentication;
using TimeSheet.ServiceLayer.services.Authentication.interfaces;

namespace TimeSheet.ServiceLayer.services.Authentication.classes
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IUserRoleRepository _userRoleRepo;
        private readonly IUserRegistrationHandlerFactory _registrationHandlerFactory;
        private readonly IJwtTokenService _jwtService;
        private readonly IMapper _mapper;

        private readonly IPasswordHasher _passwordHasher;

        public AuthService(
            IUserRepository userRepo,
            IUserRegistrationHandlerFactory registrationHandlerFactory,
            IUserRoleRepository userRoleRepo,
            IJwtTokenService jwtService,
            IPasswordHasher passwordHasher,
            IMapper mapper)
        {
            _userRepo = userRepo;
            _registrationHandlerFactory = registrationHandlerFactory;
            _userRoleRepo = userRoleRepo;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
            _mapper = mapper;
        }

        public async Task<AuthResponseDto> RegisterAsync(SignUpRequestDto dto)
        {
            var existingUser = await _userRepo.GetByEmailAsync(dto.Email);
            if (existingUser != null)
                throw new UserAlreadyExistsException(dto.Email);
            
            var user = _mapper.Map<User>(dto);

            user.PasswordHash = _passwordHasher.Hash( dto.Password);
            await _userRepo.AddAsync(user);

            var handler = _registrationHandlerFactory.GetHandler(dto.IsManager);
            await handler.AssignRoleAsync(user);

            await _userRoleRepo.SaveChangesAsync();

            var roles = await _userRoleRepo.GetRolesByUserIdAsync(user.Id);
            var roleNames = roles.Select(r => r.Role.Name).ToList();

            return new AuthResponseDto
            {
                AccessToken = _jwtService.GenerateToken(user, roleNames),
                ExpiresAt = DateTime.UtcNow.AddMinutes(60)
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);
            if (user == null)
                throw new InvalidCredentialsException();

            var result = _passwordHasher.Verify(
                dto.Password,
                user.PasswordHash
            );

            if (!result)
                throw new InvalidCredentialsException();

            var roles = await _userRoleRepo.GetRolesByUserIdAsync(user.Id);
            var roleNames = roles.Select(r => r.Role.Name).ToList();

            return new AuthResponseDto
            {
                AccessToken = _jwtService.GenerateToken(user, roleNames),
                ExpiresAt = DateTime.UtcNow.AddMinutes(60)
            };
        }
    }



}
