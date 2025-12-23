using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Rent.Auth;

namespace Rent.Pages
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnPost()
        {
            AuthState.IsAuthenticated = false;
            return RedirectToPage("/Index");
        }
    }
}
