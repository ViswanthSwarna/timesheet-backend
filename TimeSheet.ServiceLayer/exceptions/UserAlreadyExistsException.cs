namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class UserAlreadyExistsException : AppException
    {
        public UserAlreadyExistsException(string email)
            : base($"user with email '{email}' already exists") { }

    }
}
