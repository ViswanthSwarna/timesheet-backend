using System.ComponentModel.DataAnnotations;

namespace TimeSheet.ServiceLayer.models.timesheets
{
    public class TimesheetEntryDto
    {
        public Guid ProjectId { get; set; }
        public DateOnly WorkDate { get; set; }
        public decimal Hours { get; set; }
    }



}
