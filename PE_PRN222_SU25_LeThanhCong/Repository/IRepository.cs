using Repository.Entities;

namespace Repository
{
    public interface IRepository
    {
        Task<List<PantherProfile>> GetAllAsync();

        Task<PantherProfile?> GetAsync(int id);

        void Add(PantherProfile profile);

        void Update(PantherProfile profile);

        void Delete(PantherProfile profile);
    }
}
