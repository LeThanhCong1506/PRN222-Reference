using Repository.Entities;

namespace Repository
{
    public interface IAccountRepository
    {
        PantherAccount? Login(string username, string password);
    }
}
