namespace Workshop4.Application.Contracts.Orders.Models;

public sealed record OrderDto(long Id, long ShopId, OrderStateDto State);
