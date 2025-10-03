// Pages/Incidents/Details.cshtml.cs
using GiftOfTheGivers.ReliefSystem.Data;
using GiftOfTheGivers.ReliefSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiftOfTheGivers.ReliefSystem.Pages.Incidents
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        public DetailsModel(ApplicationDbContext db) => _db = db;

        public Incident? Incident { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Incident = await _db.Incidents.FindAsync(id);
            if (Incident == null) return NotFound();
            return Page();
        }
    }
}
