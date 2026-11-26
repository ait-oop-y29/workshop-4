using System.ComponentModel.DataAnnotations;

namespace Workshop4.Models;

public sealed class AddItemRequest
{
    [Range(minimum: 1, maximum: long.MaxValue)]
    public long ItemId { get; set; }

    [Range(minimum: 1, maximum: int.MaxValue)]
    public int Quantity { get; set; }
}
