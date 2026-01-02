using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using Moq;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.services.Authentication.classes;

namespace Timesheet.ServiceLayer.Services.UnitTests
{
    [TestFixture]
    public class AuthenticationHandlersAndJwtTests
    {
        #region Registration Handlers

        [Test]
        public async Task EmployeeRegistrationHandler_AssignsEmployeeRole()
        {
            var roleId = Guid.NewGuid();
            var user = new User { Id = Guid.NewGuid() };

            var roleRepo = new Mock<IRoleRepository>();
            var userRoleRepo = new Mock<IUserRoleRepository>();

            roleRepo.Setup(r => r.GetEmployeeRoleAsync())
                    .ReturnsAsync(roleId);

            var handler = new EmployeeRegistrationHandler(
                roleRepo.Object,
                userRoleRepo.Object
            );

            var result = await handler.AssignRoleAsync(user);

            Assert.That(result, Is.EqualTo(roleId));

            userRoleRepo.Verify(r => r.AddAsync(
                It.Is<UserRole>(ur =>
                    ur.UserId == user.Id &&
                    ur.RoleId == roleId)),
                Times.Once);
        }

        [Test]
        public async Task ManagerRegistrationHandler_AssignsManagerRole()
        {
            var roleId = Guid.NewGuid();
            var user = new User { Id = Guid.NewGuid() };

            var roleRepo = new Mock<IRoleRepository>();
            var userRoleRepo = new Mock<IUserRoleRepository>();

            roleRepo.Setup(r => r.GetManagerRoleAsync())
                    .ReturnsAsync(roleId);

            var handler = new ManagerRegistrationHandler(
                roleRepo.Object,
                userRoleRepo.Object
            );

            var result = await handler.AssignRoleAsync(user);

            Assert.That(result, Is.EqualTo(roleId));

            userRoleRepo.Verify(r => r.AddAsync(
                It.Is<UserRole>(ur =>
                    ur.UserId == user.Id &&
                    ur.RoleId == roleId)),
                Times.Once);
        }

        #endregion

        #region JwtTokenService

        [Test]
        public void JwtTokenService_GeneratesValidJwt_WithClaims()
        {
            var settings = new Dictionary<string, string>
            {
                { "Jwt:Key", "THIS_IS_A_VERY_SECURE_TEST_KEY_123456" },
                { "Jwt:Issuer", "TestIssuer" },
                { "Jwt:Audience", "TestAudience" },
                { "Jwt:ExpiryMinutes", "60" }
            };

            IConfiguration config = new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

            var service = new JwtTokenService(config);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "test@test.com",
                Name = "Test User"
            };

            var roles = new List<string> { "Employee", "Manager" };

            var token = service.GenerateToken(user, roles);

            Assert.That(token, Is.Not.Null);
            Assert.That(token, Is.Not.Empty);

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            Assert.That(jwt.Claims.Any(c => c.Type == JwtRegisteredClaimNames.Email));
            Assert.That(jwt.Claims.Any(c => c.Type == JwtRegisteredClaimNames.Sub));
            Assert.That(jwt.Claims.Count(c => c.Type == "role"), Is.EqualTo(2));
        }

        #endregion
    }
}
