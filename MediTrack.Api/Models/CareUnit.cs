using System.ComponentModel.DataAnnotations;

namespace Meditrack.Api.Models;

public class CareUnit
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(160)]
    public string? Location { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}