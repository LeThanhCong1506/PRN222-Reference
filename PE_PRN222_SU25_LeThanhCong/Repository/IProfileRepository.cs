using Repository.Entities;

namespace Repository
{
    public interface IProfileRepository
    {
        Task<List<PantherType>> GetTypes();

        Task<List<PantherProfile>> GetAll();

        Task<PantherProfile?> GetById(int id);

        void Add(PantherProfile profile);
        void Update(PantherProfile profile);
        void Delete(PantherProfile profile);
    }
}
