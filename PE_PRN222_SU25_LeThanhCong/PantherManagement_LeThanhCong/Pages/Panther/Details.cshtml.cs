using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Entities;
using Services;

namespace PantherManagement_LeThanhCong.Pages.Panther
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly IProfileService _profileService;

        public DetailsModel(IProfileService profileService)
        {
            _profileService = profileService;
        }

        public PantherProfile PantherProfile { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pantherprofile = await _profileService.GetProfileByIdAsync
                (id.Value);
            if (pantherprofile == null)
            {
                return NotFound();
            }
            else
            {
                PantherProfile = pantherprofile;
            }
            return Page();
        }
    }
}
