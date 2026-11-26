namespace Workshop4.Application.Orders.Models;

public sealed record OrderDto(long Id, long ShopId, OrderStateDto State);
