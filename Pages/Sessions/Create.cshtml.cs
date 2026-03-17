using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TheChronicler.Data;
using TheChronicler.Models;

namespace TheChronicler.Pages.Sessions;

[Authorize(Roles = "GM")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public CreateModel(ApplicationDbContext db)
    {
        _db = db;
    }

    [BindProperty(SupportsGet = true)]
    public int CampaignId { get; set; }

    [BindProperty]
    public SessionInput Input { get; set; } = new();

    public Campaign? Campaign { get; set; }

    public class SessionInput
    {
        [Required]
        [DataType(DataType.Date)]
        public DateTime SessionDate { get; set; } = DateTime.Today;

        [StringLength(5000)]
        public string? Notes { get; set; }
    }

    public async Task<IActionResult> OnGetAsync()
    {
        Campaign = await _db.Campaigns.FindAsync(CampaignId);
        if (Campaign == null)
            return NotFound();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            Campaign = await _db.Campaigns.FindAsync(CampaignId);
            return Page();
        }

        var session = new Session
        {
            CampaignId = CampaignId,
            SessionDate = Input.SessionDate,
            Notes = Input.Notes
        };

        _db.Sessions.Add(session);
        await _db.SaveChangesAsync();

        return RedirectToPage("Index", new { campaignId = CampaignId });
    }
}
