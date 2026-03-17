using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TheChronicler.Data;
using TheChronicler.Models;

namespace TheChronicler.Pages.Entities;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public IndexModel(ApplicationDbContext db)
    {
        _db = db;
    }

    public List<Entity> Entities { get; set; } = new();
    public Campaign? Campaign { get; set; }

    [BindProperty(SupportsGet = true)]
    public int CampaignId { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        Campaign = await _db.Campaigns.FindAsync(CampaignId);
        if (Campaign == null)
            return NotFound();

        Entities = await _db.Entities
            .Where(e => e.CampaignId == CampaignId)
            .OrderBy(e => e.Type)
            .ThenBy(e => e.Name)
            .ToListAsync();

        return Page();
    }
}
