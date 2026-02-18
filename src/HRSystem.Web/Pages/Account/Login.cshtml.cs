using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HRSystem.Web.Pages.Account;

[AllowAnonymous]
public class LoginModel : PageModel
{
    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        // Placeholder for workshop setup
        return Page();
    }
}
