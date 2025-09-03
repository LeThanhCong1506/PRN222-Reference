using Repository.Entities;

namespace Repository
{
    public class AccountRepository : IAccountRepository
    {
        private readonly Su25pantherDbContext _context;

        public AccountRepository(Su25pantherDbContext context)
        {
            _context = context;
        }
        public PantherAccount? Login(string username, string password)
        {
            var account = _context.PantherAccounts
                .FirstOrDefault(a => a.Email == username && a.Password == password);
            return account;
        }
    }
}
