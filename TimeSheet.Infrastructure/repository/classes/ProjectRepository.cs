using Microsoft.EntityFrameworkCore;
using TimeSheet.Domain;
using TimeSheet.Infrastructure.repository.interfaces;

namespace TimeSheet.Infrastructure.repository.classes
{
    public class ProjectRepository
        : Repository<Project>, IProjectRepository
    {
        public ProjectRepository(TimesheetDbContext context)
            : base(context)
        {
        }

        public async Task<List<Project>> GetAllActiveAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(t =>
                    t.IsActive == true)
                .ToListAsync();
        }

        public async Task<List<Project>> GetAssignedProjectsAsync(Guid id)
        {
            return await _dbSet
    .AsNoTracking()
    .Include(t => t.Assignments)
    .Where(t => t.Assignments.Any(a => a.UserId == id))
    .ToListAsync();

        }
    }

}
