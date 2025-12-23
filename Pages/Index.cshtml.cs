using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Rent.Auth;

namespace Rent.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string Password { get; set; } = "";

        public bool IsError { get; set; }

        public void OnGet()
        {
            IsError = false;
        }

        public IActionResult OnPost()
        {
            if (Password == "admin")
            {
                AuthState.IsAuthenticated = true;
                return RedirectToPage("/Equipment/Index");
            }

            IsError = true;
            return Page();
        }
    }
}
