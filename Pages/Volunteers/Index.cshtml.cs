// Pages/Volunteers/Index.cshtml.cs
using GiftOfTheGivers.ReliefSystem.Data;
using GiftOfTheGivers.ReliefSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GiftOfTheGivers.ReliefSystem.Pages.Volunteers
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        public IndexModel(ApplicationDbContext db) => _db = db;
        public IList<Volunteer> VolunteerList { get; set; } = new List<Volunteer>();

        public async Task OnGetAsync()
        {
            VolunteerList = await _db.Volunteers.OrderByDescending(v => v.RegisteredAt).ToListAsync();
        }
    }
}
