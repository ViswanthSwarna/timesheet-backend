using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeSheet.ServiceLayer.models.timesheets
{
    public class TimesheetSubmittedDto
    {
        public Guid Id { get; set; }
        public DateOnly WeekStart { get; set; }
        public string? EmployeeName { get; set; }
        public List<TimesheetEntryDto>? Entries { get; set; }
    }
}
