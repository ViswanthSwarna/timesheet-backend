namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class ProjectCodeAlreadyExistsException : AppException
    {
        public ProjectCodeAlreadyExistsException(string projectCode)
            : base($"Project code '{projectCode}' already exists") { }
    }



}

