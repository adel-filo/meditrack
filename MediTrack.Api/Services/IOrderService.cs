using Meditrack.Api.Dtos;

namespace Meditrack.Api.Services;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(CreateOrderRequest request);
    Task<OrderDto?> GetOrderByIdAsync(Guid id);
    Task<List<OrderDto>> GetOrdersAsync(Guid? careUnitId);
    Task<OrderDto?> UpdateStatusAsync(Guid orderId, UpdateOrderStatusRequest request);
}