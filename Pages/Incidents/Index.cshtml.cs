// Pages/Incidents/Index.cshtml.cs
using GiftOfTheGivers.ReliefSystem.Data;
using GiftOfTheGivers.ReliefSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GiftOfTheGivers.ReliefSystem.Pages.Incidents
{
	[Authorize]
	public class IndexModel : PageModel
	{
		private readonly ApplicationDbContext _db;
		public IndexModel(ApplicationDbContext db) => _db = db;

		public IList<Incident> IncidentList { get; set; } = new List<Incident>();

		public async Task OnGetAsync()
		{
			IncidentList = await _db.Incidents
								   .OrderByDescending(i => i.CreatedAt)
								   .ToListAsync();
		}
	}
}
