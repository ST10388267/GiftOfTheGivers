// Pages/Donations/Create.cshtml.cs
using GiftOfTheGivers.ReliefSystem.Data;
using GiftOfTheGivers.ReliefSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiftOfTheGivers.ReliefSystem.Pages.Donations
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        public CreateModel(ApplicationDbContext db) => _db = db;

        [BindProperty]
        public Donation Donation { get; set; } = new Donation();

        public IActionResult OnGet() => Page();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            Donation.CreatedAt = DateTime.UtcNow;
            _db.Donations.Add(Donation);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Donation created.";
            return RedirectToPage("Index");
        }
    }
}
