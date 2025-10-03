// Pages/Incidents/Edit.cshtml.cs
using GiftOfTheGivers.ReliefSystem.Data;
using GiftOfTheGivers.ReliefSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GiftOfTheGivers.ReliefSystem.Pages.Incidents
{
	[Authorize]
	public class EditModel : PageModel
	{
		private readonly ApplicationDbContext _db;
		public EditModel(ApplicationDbContext db) => _db = db;

		[BindProperty]
		public Incident Incident { get; set; } = new Incident();

		public async Task<IActionResult> OnGetAsync(int id)
		{
			var inc = await _db.Incidents.FindAsync(id);
			if (inc == null) return NotFound();
			Incident = inc;
			return Page();
		}

		public async Task<IActionResult> OnPostAsync()
		{
			if (!ModelState.IsValid) return Page();

			_db.Attach(Incident).State = EntityState.Modified;

			try
			{
				await _db.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!await _db.Incidents.AnyAsync(i => i.Id == Incident.Id))
					return NotFound();
				throw;
			}

			TempData["Success"] = $"Incident #{Incident.Id} updated.";
			return RedirectToPage("Index");
		}
	}
}
