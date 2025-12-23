using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rent.Data;
using Rent.Models;

namespace Rent.Pages.Rental
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Models.Rental? Rental { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Rental = await _context.Rentals
                .Include(r => r.Equipment)
                .Include(r => r.Client)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (Rental == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var rental = await _context.Rentals.FindAsync(id);

            if (rental != null)
            {
                _context.Rentals.Remove(rental);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
