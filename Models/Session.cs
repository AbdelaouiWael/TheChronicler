using System.ComponentModel.DataAnnotations;

namespace TheChronicler.Models;

public class Session
{
    public int Id { get; set; }

    [Required]
    public int CampaignId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime SessionDate { get; set; } = DateTime.Today;

    [StringLength(5000)]
    public string? Notes { get; set; }

    // Navigation
    public Campaign? Campaign { get; set; }
}
