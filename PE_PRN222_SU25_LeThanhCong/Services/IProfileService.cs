using Repository.Entities;

namespace Services
{
    public interface IProfileService
    {
        Task<List<PantherType>> GetAllTypesAsync();
        Task<PaintingResponse> GetAllProfilesAsync(int pageIndex, int pageSize, string search);
        Task<PantherProfile?> GetProfileByIdAsync(int id);

        void AddProfile(PantherProfile profile);
        void UpdateProfile(PantherProfile profile);
        void DeleteProfile(PantherProfile profile);
    }
}
