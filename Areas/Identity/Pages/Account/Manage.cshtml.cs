using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Shmonin.Areas.Identity.Pages.Account
{
    public class ManageModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;

        public ManageModel(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public string? Email { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Account/Login");
            Email = user.Email;
            return Page();
        }
    }
}