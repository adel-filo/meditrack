using System.ComponentModel.DataAnnotations;

namespace Meditrack.Api.Models;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CareUnitId { get; set; }

    public CareUnit? CareUnit { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Draft;

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }

    public DateTime? DeliveredAtUtc { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}