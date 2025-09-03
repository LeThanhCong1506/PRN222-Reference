using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Entities;
using Services;
using System.Security.Claims;

namespace PantherManagement_LeThanhCong.Pages;

public class IndexModel : PageModel
{
    private readonly IAccountService _accountService;

    public IndexModel(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [BindProperty]
    public PantherAccount Account { get; set; }
    public string Message { get; set; }

    public IActionResult OnGet()
    {
        if (User.Identity!.IsAuthenticated)
            return RedirectToPage("/Panther/Index");

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
        {
            Console.WriteLine(error.ErrorMessage);
        }

        if (ModelState.IsValid)
        {
            var account = _accountService.Login(Account.Email!, Account.Password!);

            if (account != null)
            {
                var claim = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, account.FullName!),
                    new Claim(ClaimTypes.Email, account.Email!),
                    new Claim(ClaimTypes.Role, account.RoleId.ToString()),
                };
                var claimsIdentity = new ClaimsIdentity(claim, CookieAuthenticationDefaults.AuthenticationScheme);
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal,
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTime.UtcNow.AddSeconds(100)
                    });
                return RedirectToPage("/Panther/Index");
            }
            else
            {
                Message = "You do not have permission to do this function";
            }
        }
        return Page();
    }
}
