using TimeSheet.Domain;
using TimeSheet.Infrastructure.repository.interfaces;

namespace TimeSheet.Infrastructure.repository.classes
{
    public class TimesheetEntryRepository
        : Repository<TimesheetEntry>, ITimesheetEntryRepository
    {
        public TimesheetEntryRepository(TimesheetDbContext context)
            : base(context)
        {
        }

    }

}
