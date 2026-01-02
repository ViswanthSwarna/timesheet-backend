using Microsoft.EntityFrameworkCore;
using TimeSheet.Domain;
using TimeSheet.Infrastructure.repository.interfaces;

namespace TimeSheet.Infrastructure.repository.classes
{
    public class ProjectAssignmentRepository
        : Repository<ProjectAssignment>, IProjectAssignmentRepository
    {
        public ProjectAssignmentRepository(TimesheetDbContext context)
            : base(context)
        {
        }

        public async Task<List<ProjectAssignment>> GetAll()
        {
            return await _dbSet
                .AsNoTracking()
                .Include(t=> t.User)
                .Include(t=> t.Project)
                .ToListAsync();
        }

        public async Task<List<ProjectAssignment>> GetActiveAssignmentsAsync(Guid employeeId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(t => t.User)
                .Include(t => t.Project)
                .Where(p => p.UserId == employeeId && p.Project.IsActive)
                .ToListAsync();
        }

        public async Task<ProjectAssignment?> GetActiveAssignmentAsync(Guid employeeId, Guid projectId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(t => t.User)
                .Include(t => t.Project)
                .Where(p => p.UserId == employeeId && p.Project.IsActive && p.ProjectId == projectId)
                .FirstOrDefaultAsync();
        }



    }

}
