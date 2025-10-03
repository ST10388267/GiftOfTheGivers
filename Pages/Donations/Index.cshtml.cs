// Pages/Donations/Index.cshtml.cs
using GiftOfTheGivers.ReliefSystem.Data;
using GiftOfTheGivers.ReliefSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GiftOfTheGivers.ReliefSystem.Pages.Donations
{
	[Authorize]
	public class IndexModel : PageModel
	{
		private readonly ApplicationDbContext _db;
		public IndexModel(ApplicationDbContext db) => _db = db;
		public IList<Donation> DonationList { get; set; } = new List<Donation>();

		public async Task OnGetAsync()
		{
			DonationList = await _db.Donations.OrderByDescending(d => d.CreatedAt).ToListAsync();
		}
	}
}
