using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TheChronicler.Data;
using TheChronicler.Models;

namespace TheChronicler.Pages.Sessions;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public IndexModel(ApplicationDbContext db)
    {
        _db = db;
    }

    public List<Session> Sessions { get; set; } = new();
    public Campaign? Campaign { get; set; }

    [BindProperty(SupportsGet = true)]
    public int CampaignId { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        Campaign = await _db.Campaigns.FindAsync(CampaignId);
        if (Campaign == null)
            return NotFound();

        Sessions = await _db.Sessions
            .Where(s => s.CampaignId == CampaignId)
            .OrderByDescending(s => s.SessionDate)
            .ToListAsync();

        return Page();
    }
}
