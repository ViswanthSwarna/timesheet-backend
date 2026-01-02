namespace TimeSheet.ServiceLayer.models.timesheets
{
    public class TimesheetCreateRequestDto
    {
        public DateOnly WeekStart { get; set; }
        public List<TimesheetEntryDto> Entries { get; set; } = new();
    }
}
