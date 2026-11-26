namespace Workshop4.Application.Orders.Models;

public sealed record OrderDetailsDto(
    long Id,
    OrderStateDto State,
    IReadOnlyCollection<OrderItemDto> Items,
    decimal TotalCost);
