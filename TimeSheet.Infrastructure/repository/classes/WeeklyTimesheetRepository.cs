using Microsoft.EntityFrameworkCore;
using TimeSheet.Constants;
using TimeSheet.Domain;
using TimeSheet.Infrastructure.repository.interfaces;

namespace TimeSheet.Infrastructure.repository.classes
{
    public class WeeklyTimesheetRepository
        : Repository<WeeklyTimeSheet>, IWeeklyTimesheetRepository
    {
        public WeeklyTimesheetRepository(TimesheetDbContext context)
            : base(context)
        {
        }

        public async Task<List<WeeklyTimeSheet>> GetSubmittedTimesheets()
        {
            return await _dbSet
                .AsNoTracking()
                .Include(t=>t.Entries)
                .Include(t=>t.User)
                .Where(t =>
                    t.Status == TimesheetStatus.Submitted)
                .ToListAsync();
        }

        public async Task SubmitAsync(Guid id) 
        {
            var existing = await _context.WeeklyTimeSheets
            .Include(t => t.Entries)
            .FirstOrDefaultAsync(t =>
                t.Id == id);
            if (existing != null)
            {
                existing.Status = TimesheetStatus.Submitted;
                _context.WeeklyTimeSheets.Update(existing);
            }
            await _context.SaveChangesAsync();
        }

        public async Task<WeeklyTimeSheet?> GetByUserAndWeekAsync(Guid userId, DateOnly weekStart)
        {
            return await _context.WeeklyTimeSheets
                .Include(t => t.Entries)
                .FirstOrDefaultAsync(t =>
                    t.UserId == userId &&
                    t.WeekStart == weekStart);
        }

    }

}
