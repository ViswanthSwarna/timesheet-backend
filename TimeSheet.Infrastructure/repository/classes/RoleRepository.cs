using TimeSheet.Domain;
using Microsoft.EntityFrameworkCore;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.Constants;

namespace TimeSheet.Infrastructure.repository.classes
{
    public class RoleRepository
        : Repository<Role>, IRoleRepository
    {
        public RoleRepository(TimesheetDbContext context)
            : base(context)
        {
        }

        public async Task<Guid> GetEmployeeRoleAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(t =>
                    t.Name == RoleNames.Employee)
                .Select(t => t.Id)
                .FirstAsync();
        }

        public async Task<Guid> GetManagerRoleAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(t =>
                    t.Name == RoleNames.Manager)
                .Select(t => t.Id)
                .FirstAsync();
        }
    }

}
