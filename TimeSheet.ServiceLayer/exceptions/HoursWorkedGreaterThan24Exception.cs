namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class HoursWorkedGreaterThan24Exception : AppException
    {
        public HoursWorkedGreaterThan24Exception()
            : base($"Hours worked can't be greater than 24 hours per day") { }

    }
}

