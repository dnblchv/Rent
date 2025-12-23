using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rent.Data;
using Rent.Models;

namespace Rent.Pages.Client
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Models.Client> ClientList { get; set; } = new List<Models.Client>();

        public string? SearchString { get; set; }
        public string? SortOrder { get; set; }

        public async Task<IActionResult> OnGetAsync(string? searchString, string? sortOrder)
        {
            if (!Rent.Auth.AuthState.IsAuthenticated)
                return RedirectToPage("/Index");

            SearchString = searchString;
            SortOrder = sortOrder;

            IQueryable<Models.Client> query = _context.Clients;

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(c => c.FullName.Contains(searchString) || c.Phone.Contains(searchString));
            }

            query = sortOrder switch
            {
                "name" => query.OrderBy(c => c.FullName),
                "name_desc" => query.OrderByDescending(c => c.FullName),
                _ => query.OrderBy(c => c.FullName)
            };

            ClientList = await query.AsNoTracking().ToListAsync();
            return Page();
        }
    }
}
