using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Workshop4.Presentation.Http.Models;

public sealed class CreateItemRequest
{
    [NotNull]
    [Required]
    [MinLength(3)]
    public string? Name { get; set; }

    [Range(minimum: 1, maximum: long.MaxValue)]
    public long CategoryId { get; set; }

    [Range(minimum: 1d, maximum: double.MaxValue)]
    public decimal Price { get; set; }
}
