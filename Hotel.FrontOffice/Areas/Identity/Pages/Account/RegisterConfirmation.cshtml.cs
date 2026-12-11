using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Hotel.FrontOffice.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterConfirmationModel : PageModel
    {
        public string? Email { get; private set; }

        public string? ReturnUrl { get; private set; }

        public IActionResult OnGet(
            string? email,
            string? returnUrl = null)
        {
            Email = email;

            ReturnUrl = Url.IsLocalUrl(returnUrl)
                ? returnUrl
                : Url.Content("~/");

            return Page();
        }
    }
}