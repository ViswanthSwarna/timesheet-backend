namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class InvalidCredentialsException : AppException
    {
        public InvalidCredentialsException()
            : base($"Invalid Credentials") { }

    }
}
