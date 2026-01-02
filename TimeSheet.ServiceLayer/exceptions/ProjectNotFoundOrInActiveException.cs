namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class ProjectNotFoundOrInActiveException : AppException
    {
        public ProjectNotFoundOrInActiveException()
            : base($"Project not assigned or inactive") { }

    }
}

