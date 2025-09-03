using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using Services;

namespace PantherManagement_LeThanhCong.Pages.Panther
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly IProfileService _profileService;

        public EditModel(IProfileService profileService)
        {
            _profileService = profileService;
        }

        [BindProperty]
        public PantherProfile PantherProfile { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pantherprofile =  await _profileService.GetProfileByIdAsync(id.Value);
            if (pantherprofile == null)
            {
                return NotFound();
            }
            PantherProfile = pantherprofile;
           ViewData["PantherTypeId"] = new SelectList(await _profileService.GetAllTypesAsync(), "PantherTypeId", "PantherTypeName");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            //if (!ModelState.IsValid)
            //{
            //    return Page();
            //}

            try
            {
                 _profileService.UpdateProfile(PantherProfile);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PantherProfileExists(PantherProfile.PantherProfileId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool PantherProfileExists(int id)
        {
            return _profileService.GetProfileByIdAsync(id) != null;
        }
    }
}
