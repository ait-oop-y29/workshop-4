using Workshop4.Application.Orders.Models;
using Workshop4.Infrastructure.Persistence.Models;

namespace Workshop4.Application.Mapping;

public static class OrderMappingExtensions
{
    public static OrderStateDto MapToDto(this OrderStateModel state) => state switch
    {
        OrderStateModel.Pending => OrderStateDto.Pending,
        OrderStateModel.Processing => OrderStateDto.Processing,
        OrderStateModel.Completed => OrderStateDto.Complted,
        OrderStateModel.Cancelled => OrderStateDto.Cancelled,
        _ => throw new InvalidOperationException($"Unknown persisted order state '{state}'."),
    };

    public static OrderDto MapToDto(this OrderModel order)
        => new(
            order.Id,
            order.ShopId,
            order.State.MapToDto());
}
