namespace TimeSheet.ServiceLayer.services.Authentication.interfaces
{
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string hash);
    }


}
