namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class DuplicateProjectEntryException : AppException
    {
        public DuplicateProjectEntryException()
            : base($"Duplicate project entry for same date") { }

    }
}

