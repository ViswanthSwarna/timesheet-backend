namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class HoursWorkedLessThanZeroException : AppException
    {
        public HoursWorkedLessThanZeroException()
            : base($"Hours worked can't be less than zero") { }

    }
}

