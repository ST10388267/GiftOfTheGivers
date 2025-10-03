// Pages/Volunteers/Create.cshtml.cs
using GiftOfTheGivers.ReliefSystem.Data;
using GiftOfTheGivers.ReliefSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiftOfTheGivers.ReliefSystem.Pages.Volunteers
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        public CreateModel(ApplicationDbContext db) => _db = db;

        [BindProperty]
        public Volunteer Volunteer { get; set; } = new Volunteer();

        public IActionResult OnGet() => Page();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            Volunteer.RegisteredAt = DateTime.UtcNow;
            _db.Volunteers.Add(Volunteer);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Volunteer registered.";
            return RedirectToPage("Index");
        }
    }
}
