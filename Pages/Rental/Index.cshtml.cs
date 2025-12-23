using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rent.Data;
using Rent.Models;

namespace Rent.Pages.Rental
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Models.Rental> RentalList { get; set; } = new List<Models.Rental>();
        public string? SearchString { get; set; }

        public async Task<IActionResult> OnGetAsync(string? searchString)
        {
            if (!Rent.Auth.AuthState.IsAuthenticated)
                return RedirectToPage("/Index");

            SearchString = searchString;

            IQueryable<Models.Rental> query = _context.Rentals
                .Include(r => r.Equipment)
                .Include(r => r.Client);

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(r =>
                    r.Equipment.Name.Contains(searchString) ||
                    r.Client.FullName.Contains(searchString));
            }

            RentalList = await query.AsNoTracking().ToListAsync();
            return Page();
        }
    }
}
