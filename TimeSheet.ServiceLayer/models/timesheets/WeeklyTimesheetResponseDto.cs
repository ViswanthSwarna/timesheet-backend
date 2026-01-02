using TimeSheet.Constants;

namespace TimeSheet.ServiceLayer.models.timesheets
{
    public class WeeklyTimesheetResponseDto
    {
        public Guid Id { get; set; }
        public DateOnly WeekStart { get; set; }
        public TimesheetStatus Status { get; set; }
        public decimal TotalHours { get; set; }
        public List<TimesheetEntryDto> Entries { get; set; } = new();
    }


}
