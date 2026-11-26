namespace Workshop4.Dto;

public sealed record OrderDto(long Id, long ShopId, OrderStateDto State);
