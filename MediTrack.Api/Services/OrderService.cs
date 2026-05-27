using Meditrack.Api.Data;
using Meditrack.Api.Dtos;
using Meditrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Meditrack.Api.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _dbContext;

    public OrderService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request)
    {
        var careUnitExists = await _dbContext.CareUnits.AnyAsync(c => c.Id == request.CareUnitId);

        if (!careUnitExists)
        {
            throw new InvalidOperationException("Care unit was not found.");
        }

        var requestedMedicationIds = request.Items
            .Select(i => i.MedicationId)
            .Distinct()
            .ToList();

        var existingMedicationIds = await _dbContext.Medications
            .Where(m => requestedMedicationIds.Contains(m.Id))
            .Select(m => m.Id)
            .ToListAsync();

        if (existingMedicationIds.Count != requestedMedicationIds.Count)
        {
            throw new InvalidOperationException("One or more medications were not found.");
        }

        var groupedItems = request.Items
            .GroupBy(i => i.MedicationId)
            .Select(g => new OrderItem
            {
                MedicationId = g.Key,
                Quantity = g.Sum(x => x.Quantity)
            })
            .ToList();

        var order = new Order
        {
            CareUnitId = request.CareUnitId,
            Notes = request.Notes,
            Status = OrderStatus.Draft,
            Items = groupedItems
        };

        _dbContext.Orders.Add(order);
        await _dbContext.SaveChangesAsync();

        var savedOrder = await GetOrderByIdAsync(order.Id);

        return savedOrder!;
    }

    public async Task<OrderDto?> GetOrderByIdAsync(Guid id)
    {
        var order = await _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.CareUnit)
            .Include(o => o.Items)
            .ThenInclude(i => i.Medication)
            .FirstOrDefaultAsync(o => o.Id == id);

        return order is null ? null : MapToDto(order);
    }

    public async Task<List<OrderDto>> GetOrdersAsync(Guid? careUnitId)
    {
        var query = _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.CareUnit)
            .Include(o => o.Items)
            .ThenInclude(i => i.Medication)
            .AsQueryable();

        if (careUnitId.HasValue)
        {
            query = query.Where(o => o.CareUnitId == careUnitId.Value);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAtUtc)
            .ToListAsync();

        return orders.Select(MapToDto).ToList();
    }

    public async Task<OrderDto?> UpdateStatusAsync(Guid orderId, UpdateOrderStatusRequest request)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        var order = await _dbContext.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Medication)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order is null)
        {
            return null;
        }

        if (!IsValidStatusTransition(order.Status, request.Status))
        {
            throw new InvalidOperationException($"Invalid status transition from {order.Status} to {request.Status}.");
        }

        var previousStatus = order.Status;

        order.Status = request.Status;
        order.UpdatedAtUtc = DateTime.UtcNow;

        if (request.Status == OrderStatus.Delivered && previousStatus != OrderStatus.Delivered)
        {
            foreach (var item in order.Items)
            {
                if (item.Medication is null)
                {
                    throw new InvalidOperationException("Medication was not loaded correctly.");
                }

                item.Medication.CurrentStock += item.Quantity;
                item.Medication.UpdatedAtUtc = DateTime.UtcNow;
            }

            order.DeliveredAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetOrderByIdAsync(order.Id);
    }

    private static bool IsValidStatusTransition(OrderStatus currentStatus, OrderStatus nextStatus)
    {
        return currentStatus switch
        {
            OrderStatus.Draft => nextStatus == OrderStatus.Sent,
            OrderStatus.Sent => nextStatus == OrderStatus.Confirmed,
            OrderStatus.Confirmed => nextStatus == OrderStatus.Delivered,
            OrderStatus.Delivered => false,
            _ => false
        };
    }

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            CareUnitId = order.CareUnitId,
            CareUnitName = order.CareUnit?.Name ?? string.Empty,
            Status = order.Status,
            Notes = order.Notes,
            CreatedAtUtc = order.CreatedAtUtc,
            DeliveredAtUtc = order.DeliveredAtUtc,
            Items = order.Items.Select(i => new OrderItemDto
            {
                MedicationId = i.MedicationId,
                MedicationName = i.Medication?.Name ?? string.Empty,
                AtcCode = i.Medication?.AtcCode ?? string.Empty,
                Form = i.Medication?.Form ?? string.Empty,
                Strength = i.Medication?.Strength ?? string.Empty,
                Quantity = i.Quantity
            }).ToList()
        };
    }
}