namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class InvalidDateRangeException : AppException
    {
        public InvalidDateRangeException()
            : base($"Start Date must be earlier than or equal to End Date") { }
    }
}
