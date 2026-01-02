namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class TimesheetAlreadySubmittedException : AppException
    {
        public TimesheetAlreadySubmittedException()
            : base("Timesheet has already been submitted") { }
    }



}
