namespace Workshop4.Dto;

public sealed record OrderDetailsDto(
    long Id,
    OrderStateDto State,
    IReadOnlyCollection<OrderItemDto> Items,
    decimal TotalCost);
