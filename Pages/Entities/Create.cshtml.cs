using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TheChronicler.Data;
using TheChronicler.Models;

namespace TheChronicler.Pages.Entities;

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
    public EntityInput Input { get; set; } = new();

    public Campaign? Campaign { get; set; }

    public class EntityInput
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        public EntityType Type { get; set; } = EntityType.Character;

        [Required]
        public string Status { get; set; } = "Alive";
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

        var entity = new Entity
        {
            CampaignId = CampaignId,
            Name = Input.Name,
            Description = Input.Description,
            Type = Input.Type,
            Status = Input.Status
        };

        _db.Entities.Add(entity);
        await _db.SaveChangesAsync();

        return RedirectToPage("Index", new { campaignId = CampaignId });
    }
}
