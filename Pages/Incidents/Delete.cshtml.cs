// Pages/Incidents/Delete.cshtml.cs
using GiftOfTheGivers.ReliefSystem.Data;
using GiftOfTheGivers.ReliefSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiftOfTheGivers.ReliefSystem.Pages.Incidents
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        public DeleteModel(ApplicationDbContext db) => _db = db;

        [BindProperty]
        public Incident? Incident { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Incident = await _db.Incidents.FindAsync(id);
            if (Incident == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var inc = await _db.Incidents.FindAsync(id);
            if (inc != null)
            {
                _db.Incidents.Remove(inc);
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Incident #{id} deleted.";
            }
            return RedirectToPage("Index");
        }
    }
}
