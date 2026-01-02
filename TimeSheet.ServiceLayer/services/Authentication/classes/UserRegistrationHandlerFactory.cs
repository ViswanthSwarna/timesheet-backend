using Microsoft.Extensions.DependencyInjection;
using TimeSheet.ServiceLayer.services.Authentication.interfaces;

namespace TimeSheet.ServiceLayer.services.Authentication.classes
{
    public class UserRegistrationHandlerFactory : IUserRegistrationHandlerFactory
    {
        private readonly IServiceProvider _provider;

        public UserRegistrationHandlerFactory(IServiceProvider provider)
        {
            _provider = provider;
        }

        public IUserRegistrationHandler GetHandler(bool isManager)
        {
            return isManager
                ? _provider.GetRequiredService<ManagerRegistrationHandler>()
                : _provider.GetRequiredService<EmployeeRegistrationHandler>();
        }
    }

}
