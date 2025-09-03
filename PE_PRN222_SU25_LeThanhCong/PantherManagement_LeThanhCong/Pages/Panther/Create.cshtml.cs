using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Repository.Entities;
using Services;

namespace PantherManagement_LeThanhCong.Pages.Panther
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly IProfileService _profileService;

        public CreateModel(IProfileService profileService)
        {
            _profileService = profileService;
        }

        public async Task<IActionResult> OnGet()
        {
            ViewData["PantherTypeId"] = new SelectList(await _profileService.GetAllTypesAsync(), "PantherTypeId", "PantherTypeName");
            return Page();
        }

        [BindProperty]
        public PantherProfile PantherProfile { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            //if (!ModelState.IsValid)
            //{
            //    return Page();
            //}

            _profileService.AddProfile(PantherProfile);

            return RedirectToPage("./Index");
        }
    }
}
