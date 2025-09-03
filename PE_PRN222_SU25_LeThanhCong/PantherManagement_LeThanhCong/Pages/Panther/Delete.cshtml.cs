using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using PantherManagement_LeThanhCong.Hubs;
using Repository.Entities;
using Services;

namespace PantherManagement_LeThanhCong.Pages.Panther
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly IProfileService _profileService;
        private readonly IHubContext<PantherHub> _hubContext;

        public DeleteModel(IProfileService profileServices, IHubContext<PantherHub> hubContext)
        {
            _profileService = profileServices;
            _hubContext = hubContext;
        }

        [BindProperty]
        public PantherProfile PantherProfile { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pantherprofile = await _profileService.GetProfileByIdAsync(id.Value);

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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pantherprofile = await _profileService.GetProfileByIdAsync(id.Value);
            if (pantherprofile != null)
            {
                PantherProfile = pantherprofile;
                _profileService.DeleteProfile(PantherProfile);
            }

            await _hubContext.Clients.All.SendAsync("ReceiveUpdate");

            return RedirectToPage("./Index");
        }
    }
}
