using Application.Abstractions.Messaging;

namespace Application.Products.Create;

/// <summary>
/// Command to create a new product.
/// </summary>
public sealed record CreateProductCommand(
    string Name,
    string? Description,
    string? Sku,
    int PriceCents,
    string Currency,
    int CategoryId) : ICommand<ProductResponse>;
