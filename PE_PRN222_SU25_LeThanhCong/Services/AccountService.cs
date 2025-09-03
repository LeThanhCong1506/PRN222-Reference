using Repository.Entities;
using Repository;

namespace Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository? _accountRepository;

        public AccountService(IAccountRepository? accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public PantherAccount? Login(string username, string password)
        {
            return _accountRepository?.Login(username, password);
        }
    }
}
