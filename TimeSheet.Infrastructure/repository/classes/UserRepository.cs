using Microsoft.EntityFrameworkCore;
using System;
using TimeSheet.Constants;
using TimeSheet.Domain;
using TimeSheet.Infrastructure.repository.interfaces;

namespace TimeSheet.Infrastructure.repository.classes
{
    public class UserRepository
        : Repository<User>, IUserRepository
    {
        private readonly TimesheetDbContext context;
        public UserRepository(TimesheetDbContext context)
            : base(context)
        {
            this.context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(t =>
                    t.Email == email)
                .FirstOrDefaultAsync();
        }

        public async Task<List<User>?> GetAllEmployeesAsync()
        {
            return await context.UserRoles.Where(x=>x.Role.Name == RoleNames.Employee).Select(x => x.User).ToListAsync();
        }
    }

}
