using System.ComponentModel.DataAnnotations;

namespace TheChronicler.Models;

public class Entity
{
    public int Id { get; set; }

    [Required]
    public int CampaignId { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    public EntityType Type { get; set; } = EntityType.Character;

    [Required]
    public string Status { get; set; } = "Alive";

    // Navigation
    public Campaign? Campaign { get; set; }
}
