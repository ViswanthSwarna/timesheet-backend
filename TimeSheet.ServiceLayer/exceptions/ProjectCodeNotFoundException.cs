namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class ProjectCodeNotFoundException : AppException
    {
        public ProjectCodeNotFoundException(string projectCode)
            : base($"Project code '{projectCode}' not found") { }
    }



}
