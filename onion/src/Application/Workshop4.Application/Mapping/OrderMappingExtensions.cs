using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Contracts.Orders.Models;
using Workshop4.Domain.Items;
using Workshop4.Domain.Orders;
using Workshop4.Domain.Orders.States;
using Workshop4.Domain.Shops;
using Workshop4.Domain.ValueObjects;

namespace Workshop4.Application.Mapping;

public static class OrderMappingExtensions
{
    public static OrderStateDto MapToDto(this OrderState state) => state switch
    {
        OrderState.Pending => OrderStateDto.Pending,
        OrderState.Processing => OrderStateDto.Processing,
        OrderState.Completed => OrderStateDto.Complted,
        OrderState.Cancelled => OrderStateDto.Cancelled,
        _ => throw new ArgumentOutOfRangeException(
            nameof(state),
            state,
            null),
    };

    public static OrderDto MapToDto(this Order order)
        => new OrderDto(
            order.Id.Value,
            order.ShopId.Value,
            order.State.State.MapToDto());

    public static OrderModel MapToModel(this Order order)
    {
        OrderState orderState = order.State.State;

        OrderStateModel state = orderState switch
        {
            OrderState.Pending => OrderStateModel.Pending,
            OrderState.Processing => OrderStateModel.Processing,
            OrderState.Completed => OrderStateModel.Completed,
            OrderState.Cancelled => OrderStateModel.Cancelled,
            _ => throw new ArgumentOutOfRangeException(
                nameof(order),
                orderState,
                "Unknown order state."),
        };

        return new OrderModel(
            order.Id.Value,
            order.ShopId.Value,
            state);
    }

    public static Order MapToDomain(this OrderModel order)
    {
        IOrderState state = order.State switch
        {
            OrderStateModel.Pending => new PendingOrderState(),
            OrderStateModel.Processing => new ProcessingOrderState(),
            OrderStateModel.Completed => new CompletedOrderState(),
            OrderStateModel.Cancelled => new CancelledOrderState(),
            _ => throw new InvalidOperationException($"Unknown persisted order state '{order.State}'."),
        };

        return new Order(
            new OrderId(order.Id),
            new ShopId(order.ShopId),
            state);
    }

    public static OrderItem MapToDomain(this OrderItemModel orderItem)
    {
        return new OrderItem(
            new OrderId(orderItem.OrderId),
            new ItemId(orderItem.ItemId),
            new Quantity(orderItem.Quantity));
    }
}
