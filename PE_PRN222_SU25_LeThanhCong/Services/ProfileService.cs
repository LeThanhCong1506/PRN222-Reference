using Repository;
using Repository.Entities;

namespace Services
{
    public class ProfileService : IProfileService
    {
        private readonly IProfileRepository _profileRepository;

        public ProfileService(IProfileRepository profileRepository)
        {
            _profileRepository = profileRepository;
        }

        public void AddProfile(PantherProfile profile)
        {
            _profileRepository.Add(profile);
        }

        public void DeleteProfile(PantherProfile profile)
        {
            _profileRepository.Delete(profile);
        }

        public async Task<PaintingResponse> GetAllProfilesAsync(int pageIndex, int pageSize, string search)
        {
            var list = await _profileRepository.GetAll();

            if (!string.IsNullOrEmpty(search))
            {
                string lowerSearch = search.ToLower();
                list = list.Where(x =>
                    (x.PantherName?.ToLower().Contains(lowerSearch) ?? false) ||
                    (x.PantherType?.PantherTypeName?.ToLower().Contains(lowerSearch) ?? false) ||
                    (x.Weight?.ToString().Contains(lowerSearch) ?? false)
                ).ToList();
            }

            int count = list.Count;
            int totalPages = (int)Math.Ceiling((double)count / pageSize);

            var pagedProfiles = list.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

            var response = new PaintingResponse
            {
                Profiles = pagedProfiles,
                TotalPages = totalPages,
                PageIndex = pageIndex
            };
            return response;
        }

        public Task<List<PantherType>> GetAllTypesAsync()
        {
            return _profileRepository.GetTypes();
        }

        public Task<PantherProfile?> GetProfileByIdAsync(int id)
        {
            return _profileRepository.GetById(id);
        }

        public void UpdateProfile(PantherProfile profile)
        {
            _profileRepository.Update(profile);
        }
    }
}
