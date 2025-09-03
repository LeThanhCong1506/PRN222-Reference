using Microsoft.EntityFrameworkCore;
using Repository.Entities;

namespace Repository
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly Su25pantherDbContext _context;

        public ProfileRepository(Su25pantherDbContext context)
        {
            _context = context;
        }

        public void Add(PantherProfile profile)
        {
            _context.PantherProfiles.Add(profile);
            _context.SaveChanges();
        }

        public void Delete(PantherProfile profile)
        {
            _context.PantherProfiles.Remove(profile);
            _context.SaveChanges();
        }

        public Task<List<PantherProfile>> GetAll()
        {
            return _context.PantherProfiles.Include(l => l.PantherType).ToListAsync();
        }

        public Task<PantherProfile?> GetById(int id)
        {
            return _context.PantherProfiles.Include(l => l.PantherType).FirstOrDefaultAsync(p => p.PantherProfileId == id);
        }

        public Task<List<PantherType>> GetTypes()
        {
            return _context.PantherTypes.ToListAsync();
        }

        public void Update(PantherProfile profile)
        {
            _context.PantherProfiles.Update(profile);
            _context.SaveChanges();
        }
    }
}
