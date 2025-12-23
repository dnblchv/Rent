using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rent.Auth;
using Rent.Data;
using Rent.Models;

namespace Rent.Pages.Equipment
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Models.Equipment> EquipmentList { get; set; } = new List<Models.Equipment>();

        public string? SearchString { get; set; }
        public string? SortOrder { get; set; }

        public async Task<IActionResult> OnGetAsync(string? searchString, string? sortOrder)
        {
            if (!AuthState.IsAuthenticated)
                return RedirectToPage("/Index");
                
            SearchString = searchString;
            SortOrder = sortOrder;

            IQueryable<Models.Equipment> query = _context.Equipments;

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(e =>
                    e.Name.Contains(searchString) ||
                    e.Category.Contains(searchString));
            }

            query = sortOrder switch
            {
                "price" => query.OrderBy(e => e.DailyPrice),
                "price_desc" => query.OrderByDescending(e => e.DailyPrice),
                _ => query.OrderBy(e => e.Name)
            };

            EquipmentList = await query.AsNoTracking().ToListAsync();
            return Page();
        }
    }
}
