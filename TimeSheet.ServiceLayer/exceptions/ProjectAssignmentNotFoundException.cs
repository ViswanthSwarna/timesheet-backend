namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class ProjectAssignmentNotFoundException : AppException
    {
        public ProjectAssignmentNotFoundException()
            : base($"Project assignment not found") { }

    }
}

