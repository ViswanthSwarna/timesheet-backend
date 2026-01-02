namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class WorkDateOutsideAssignmentException : AppException
    {
        public WorkDateOutsideAssignmentException(string workDate)
            : base($"Work date {workDate} outside assignment period") { }
    }



}

