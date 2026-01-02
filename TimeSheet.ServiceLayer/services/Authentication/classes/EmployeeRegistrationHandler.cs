using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.services.Authentication.interfaces;

namespace TimeSheet.ServiceLayer.services.Authentication.classes
{
    public class EmployeeRegistrationHandler : IUserRegistrationHandler
    {
        private readonly IRoleRepository _roleRepo;
        private readonly IUserRoleRepository _userRoleRepo;

        public EmployeeRegistrationHandler(
            IRoleRepository roleRepo,
            IUserRoleRepository userRoleRepo)
        {
            _roleRepo = roleRepo;
            _userRoleRepo = userRoleRepo;
        }

        public async Task<Guid> AssignRoleAsync(User user)
        {
            var roleId = await _roleRepo.GetEmployeeRoleAsync();

            await _userRoleRepo.AddAsync(new UserRole
            {
                UserId = user.Id,
                RoleId = roleId
            });

            return roleId;
        }
    }


}
