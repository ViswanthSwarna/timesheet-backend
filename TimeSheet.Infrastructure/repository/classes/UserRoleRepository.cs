using TimeSheet.Domain;
using Microsoft.EntityFrameworkCore;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.Constants;

namespace TimeSheet.Infrastructure.repository.classes
{
    public class UserRoleRepository
        : Repository<UserRole>, IUserRoleRepository
    {
        public UserRoleRepository(TimesheetDbContext context)
            : base(context)
        {
        }

        public async Task<List<UserRole>> GetRolesByUserIdAsync(Guid userId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(t => t.Role)
                .Where(t =>
                    t.UserId == userId)
                .ToListAsync();
        }
    }

}
