using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Rent.Data;
using Rent.Models;

namespace Rent.Pages.Rental
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Models.Rental? Rental { get; set; }

        public List<SelectListItem> EquipmentList { get; set; } = new();
        public List<SelectListItem> ClientList { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Rental = await _context.Rentals.FindAsync(id);

            if (Rental == null)
                return NotFound();

            EquipmentList = await _context.Equipments
                .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.Name })
                .ToListAsync();

            ClientList = await _context.Clients
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.FullName })
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Rental == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                EquipmentList = await _context.Equipments
                    .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.Name })
                    .ToListAsync();

                ClientList = await _context.Clients
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.FullName })
                    .ToListAsync();

                return Page();
            }

            _context.Attach(Rental).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
