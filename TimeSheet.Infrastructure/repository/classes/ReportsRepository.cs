
using TimeSheet.Constants;
using TimeSheet.Infrastructure.Repositories.Reports;
using TimeSheet.Infrastructure.repository.interfaces;
using Microsoft.EntityFrameworkCore;

namespace TimeSheet.Infrastructure.repository.classes
{
        public class ReportsRepository : IReportsRepository
        {
            private readonly TimesheetDbContext _context;

            public ReportsRepository(TimesheetDbContext context)
            {
                _context = context;
            }

            public async Task<List<EmployeeHoursAggregation>> GetEmployeeSummaryAsync(
                DateOnly fromDate,
                DateOnly toDate)
            {
                return await _context.TimesheetEntries
                    .AsNoTracking()
                    .Where(e =>
                        e.WeeklyTimeSheet.Status == TimesheetStatus.Approved &&
                        e.WorkDate >= fromDate &&
                        e.WorkDate <= toDate)
                    .GroupBy(e => new
                    {
                        e.WeeklyTimeSheet.UserId,
                        e.WeeklyTimeSheet.User.Name
                    })
                    .Select(g => new EmployeeHoursAggregation
                    {
                        EmployeeId = g.Key.UserId,
                        EmployeeName = g.Key.Name,
                        TotalHours = g.Sum(x => x.Hours),
                        BillableHours = g.Where(x => x.Project.Billable).Sum(x => x.Hours),
                        NonBillableHours = g.Where(x => !x.Project.Billable).Sum(x => x.Hours),
                        ProjectCount = g.Select(x => x.ProjectId).Distinct().Count(),
                        DistinctDays = g.Select(x => x.WorkDate).Distinct().Count()
                    })
                    .OrderByDescending(x => x.TotalHours)
                    .ToListAsync();
            }

            public async Task<List<ProjectHoursAggregation>> GetProjectSummaryAsync(
                DateOnly fromDate,
                DateOnly toDate)
            {
                return await _context.TimesheetEntries
                    .AsNoTracking()
                    .Where(t =>
                        t.WeeklyTimeSheet.Status == TimesheetStatus.Approved &&
                        t.WorkDate >= fromDate &&
                        t.WorkDate <= toDate)
                    .GroupBy(t => new
                    {
                        t.Project.ProjectCode,
                        t.Project.ProjectName,
                        t.Project.ClientName,
                        t.Project.Billable
                    })
                    .Select(g => new ProjectHoursAggregation
                    {
                        ProjectCode = g.Key.ProjectCode,
                        ProjectName = g.Key.ProjectName,
                        ClientName = g.Key.ClientName,
                        Billable = g.Key.Billable,
                        TotalHours = g.Sum(x => x.Hours),
                        EmployeeCount = g
                            .Select(x => x.WeeklyTimeSheet.UserId)
                            .Distinct()
                            .Count()
                    })
                    .OrderByDescending(x => x.TotalHours)
                    .ToListAsync();
            }

            public async Task<BillableAggregation?> GetBillableSummaryAsync(
                DateOnly fromDate,
                DateOnly toDate)
            {
                return await _context.TimesheetEntries
                    .AsNoTracking()
                    .Where(t =>
                        t.WorkDate >= fromDate &&
                        t.WorkDate <= toDate &&
                        t.WeeklyTimeSheet.Status == TimesheetStatus.Approved)
                    .GroupBy(_ => 1)
                    .Select(g => new BillableAggregation
                    {
                        BillableHours = g.Where(x => x.Project.Billable).Sum(x => x.Hours),
                        NonBillableHours = g.Where(x => !x.Project.Billable).Sum(x => x.Hours)
                    })
                    .FirstOrDefaultAsync();
            }
        }
    }


