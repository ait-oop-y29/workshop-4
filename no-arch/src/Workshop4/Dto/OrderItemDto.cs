namespace Workshop4.Dto;

public sealed record OrderItemDto(long OrderId, ItemDto Item, int Quantity);
