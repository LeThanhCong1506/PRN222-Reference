using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Entities;
using Services;

namespace PantherManagement_LeThanhCong.Pages.Panther
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IProfileService _profileService;

        public IndexModel(IProfileService profileService)
        {
            _profileService = profileService;
        }
        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public int PageIndex { get; set; } = 1;
        public int TotalPages { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageSize { get; set; } = 1;
        public IList<PantherProfile> PantherProfile { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var result = await _profileService.GetAllProfilesAsync(pageIndex: PageIndex, pageSize: PageSize, search: SearchString!);
            PantherProfile = result.Profiles!;
            TotalPages = result.TotalPages;
            PageIndex = result.PageIndex;
        }
    }
}
