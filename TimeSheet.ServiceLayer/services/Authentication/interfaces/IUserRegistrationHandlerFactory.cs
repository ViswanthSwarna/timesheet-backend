namespace TimeSheet.ServiceLayer.services.Authentication.interfaces
{
    public interface IUserRegistrationHandlerFactory
    {
        IUserRegistrationHandler GetHandler(bool isManager);
    }



}
