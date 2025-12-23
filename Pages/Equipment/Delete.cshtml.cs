using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Rent.Data;

namespace Rent.Pages.Equipment
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Models.Equipment Equipment { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Equipment = await _context.Equipments.FindAsync(id);

            if (Equipment == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var equipment = await _context.Equipments.FindAsync(id);

            if (equipment != null)
            {
                _context.Equipments.Remove(equipment);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
