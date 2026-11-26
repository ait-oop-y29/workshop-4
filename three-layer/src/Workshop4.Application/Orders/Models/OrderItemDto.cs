using Workshop4.Application.Items.Models;

namespace Workshop4.Application.Orders.Models;

public sealed record OrderItemDto(long OrderId, ItemDto Item, int Quantity);
