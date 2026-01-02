namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class ProjectAlreadyAssignedException : AppException
    {
        public ProjectAlreadyAssignedException(string employee)
            : base($"This Project already assigned to employee:{employee}") { }

    }
}

