namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class ManagerCommentRequiredException : AppException
    {
        public ManagerCommentRequiredException()
            : base($"Comment required for rejection") { }
    }



}
