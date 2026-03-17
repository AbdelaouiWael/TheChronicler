using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TheChronicler.Models;

public class Campaign
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required]
    public string Status { get; set; } = "Active";

    [Required]
    public string OwnerId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public IdentityUser? Owner { get; set; }
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
    public ICollection<Entity> Entities { get; set; } = new List<Entity>();
}
