using System.ComponentModel.DataAnnotations;

namespace Meditrack.Api.Models;

public class Medication
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string AtcCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Form { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Strength { get; set; } = string.Empty;

    public int CurrentStock { get; set; }

    public int MinimumStock { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}