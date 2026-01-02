using AutoMapper;
using Moq;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.exceptions;
using TimeSheet.ServiceLayer.models.authentication;
using TimeSheet.ServiceLayer.services.Authentication.classes;
using TimeSheet.ServiceLayer.services.Authentication.interfaces;

namespace Timesheet.ServiceLayer.Services.UnitTests
{
    [TestFixture]
    public class AuthServiceTests
    {
        private Mock<IUserRepository> _userRepo;
        private Mock<IUserRoleRepository> _userRoleRepo;
        private Mock<IUserRegistrationHandlerFactory> _handlerFactory;
        private Mock<IUserRegistrationHandler> _handler;
        private Mock<IJwtTokenService> _jwtService;
        private Mock<IPasswordHasher> _passwordHasher;
        private Mock<IMapper> _mapper;

        private AuthService _service;

        [SetUp]
        public void Setup()
        {
            _userRepo = new Mock<IUserRepository>();
            _userRoleRepo = new Mock<IUserRoleRepository>();
            _handlerFactory = new Mock<IUserRegistrationHandlerFactory>();
            _handler = new Mock<IUserRegistrationHandler>();
            _jwtService = new Mock<IJwtTokenService>();
            _passwordHasher = new Mock<IPasswordHasher>();
            _mapper = new Mock<IMapper>();

            _service = new AuthService(
                _userRepo.Object,
                _handlerFactory.Object,
                _userRoleRepo.Object,
                _jwtService.Object,
                _passwordHasher.Object,
                _mapper.Object
            );
        }

        #region RegisterAsync

        [Test]
        public void RegisterAsync_WhenUserAlreadyExists_ThrowsException()
        {
            var dto = new SignUpRequestDto { Email = "test@test.com" };

            _userRepo
                .Setup(r => r.GetByEmailAsync(dto.Email))
                .ReturnsAsync(new User());

            Assert.ThrowsAsync<UserAlreadyExistsException>(
                () => _service.RegisterAsync(dto));
        }

        [Test]
        public async Task RegisterAsync_WhenValid_ReturnsAuthResponse()
        {
            var dto = new SignUpRequestDto
            {
                Email = "test@test.com",
                Password = "password",
                Name = "Test",
                IsManager = false
            };

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = dto.Email,
                Name = dto.Name
            };

            _userRepo.Setup(r => r.GetByEmailAsync(dto.Email))
                     .ReturnsAsync((User)null);

            _mapper.Setup(m => m.Map<User>(dto))
                   .Returns(user);

            _passwordHasher.Setup(h => h.Hash(dto.Password))
                           .Returns("hashed");

            _handlerFactory.Setup(f => f.GetHandler(dto.IsManager))
                           .Returns(_handler.Object);

            _handler.Setup(h => h.AssignRoleAsync(user))
                    .ReturnsAsync(Guid.NewGuid());

            _userRoleRepo.Setup(r => r.GetRolesByUserIdAsync(user.Id))
                         .ReturnsAsync(new List<UserRole>
                         {
                             new UserRole
                             {
                                 Role = new Role { Name = "Employee" }
                             }
                         });

            _jwtService.Setup(j => j.GenerateToken(user, It.IsAny<List<string>>()))
                       .Returns("jwt-token");

            var result = await _service.RegisterAsync(dto);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.AccessToken, Is.EqualTo("jwt-token"));
        }

        #endregion

        #region LoginAsync

        [Test]
        public void LoginAsync_WhenUserNotFound_ThrowsException()
        {
            var dto = new LoginRequestDto { Email = "x@test.com" };

            _userRepo.Setup(r => r.GetByEmailAsync(dto.Email))
                     .ReturnsAsync((User)null);

            Assert.ThrowsAsync<InvalidCredentialsException>(
                () => _service.LoginAsync(dto));
        }

        [Test]
        public void LoginAsync_WhenPasswordInvalid_ThrowsException()
        {
            var dto = new LoginRequestDto
            {
                Email = "test@test.com",
                Password = "wrong"
            };

            var user = new User
            {
                Id = Guid.NewGuid(),
                PasswordHash = "hash"
            };

            _userRepo.Setup(r => r.GetByEmailAsync(dto.Email))
                     .ReturnsAsync(user);

            _passwordHasher.Setup(h =>
                    h.Verify(dto.Password, user.PasswordHash))
                .Returns(false);

            Assert.ThrowsAsync<InvalidCredentialsException>(
                () => _service.LoginAsync(dto));
        }

        [Test]
        public async Task LoginAsync_WhenValid_ReturnsAuthResponse()
        {
            var dto = new LoginRequestDto
            {
                Email = "test@test.com",
                Password = "password"
            };

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = dto.Email,
                Name = "Test",
                PasswordHash = "hash"
            };

            _userRepo.Setup(r => r.GetByEmailAsync(dto.Email))
                     .ReturnsAsync(user);

            _passwordHasher.Setup(h =>
                    h.Verify(dto.Password, user.PasswordHash))
                .Returns(true);

            _userRoleRepo.Setup(r => r.GetRolesByUserIdAsync(user.Id))
                         .ReturnsAsync(new List<UserRole>
                         {
                             new UserRole
                             {
                                 Role = new Role { Name = "Employee" }
                             }
                         });

            _jwtService.Setup(j => j.GenerateToken(user, It.IsAny<List<string>>()))
                       .Returns("jwt-token");

            var result = await _service.LoginAsync(dto);

            Assert.That(result.AccessToken, Is.EqualTo("jwt-token"));
        }

        #endregion
    }
}
