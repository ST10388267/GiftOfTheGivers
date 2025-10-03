// Pages/Incidents/Create.cshtml.cs
using GiftOfTheGivers.ReliefSystem.Data;
using GiftOfTheGivers.ReliefSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiftOfTheGivers.ReliefSystem.Pages.Incidents
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        public CreateModel(ApplicationDbContext db) => _db = db;

        [BindProperty]
        public Incident Incident { get; set; } = new Incident();

        public IActionResult OnGet() => Page();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            Incident.CreatedAt = DateTime.UtcNow;
            _db.Incidents.Add(Incident);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Incident #{Incident.Id} created.";
            return RedirectToPage("Index");
        }
    }
}
