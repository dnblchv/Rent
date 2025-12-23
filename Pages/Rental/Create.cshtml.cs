using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Rent.Data;
using Rent.Models;

namespace Rent.Pages.Rental
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Models.Rental Rental { get; set; } = new();

        public List<SelectListItem> EquipmentList { get; set; } = new();
        public List<SelectListItem> ClientList { get; set; } = new();

        public async Task OnGetAsync()
        {
        EquipmentList = await _context.Equipments
            .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.Name })
            .ToListAsync();

        ClientList = await _context.Clients
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.FullName })
            .ToListAsync();

         // Устанавливаем даты по умолчанию на сегодня
        Rental.StartDate = DateOnly.FromDateTime(DateTime.Today);
        Rental.EndDate = DateOnly.FromDateTime(DateTime.Today);
        }


        public async Task<IActionResult> OnPostAsync()
{
    if (!ModelState.IsValid)
    {
        var errors = string.Join("; ", ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage));
        Console.WriteLine("ModelState invalid: " + errors);

        await OnGetAsync(); // перезаполняем select
        return Page();
    }

    _context.Rentals.Add(Rental);
    await _context.SaveChangesAsync();

    return RedirectToPage("Index");
}

    }
}
