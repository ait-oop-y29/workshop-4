using Workshop4.Application.Contracts.Items.Models;

namespace Workshop4.Application.Contracts.Orders.Models;

public sealed record OrderItemDto(long OrderId, ItemDto Item, int Quantity);
