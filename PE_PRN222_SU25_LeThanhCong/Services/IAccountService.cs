using Repository.Entities;

namespace Services
{
    public interface IAccountService
    {
        PantherAccount? Login(string username, string password);
    }
}
