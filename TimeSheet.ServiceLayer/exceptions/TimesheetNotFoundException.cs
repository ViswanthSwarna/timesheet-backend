namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class TimesheetNotFoundException : AppException
    {
        public TimesheetNotFoundException()
            : base($"Timesheet not found") { }
    }



}
