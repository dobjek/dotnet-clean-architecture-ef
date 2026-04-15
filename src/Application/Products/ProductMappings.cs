using Domain.Entities;

namespace Application.Products;

/// <summary>
/// Maps between <see cref="Product"/> domain entities and <see cref="ProductResponse"/> DTOs.
/// </summary>
public static class ProductMappings
{
    public static ProductResponse ToResponse(Product product) =>
        new(
            PublicId: product.PublicId,
            Name: product.Name,
            Description: product.Description,
            Sku: product.Sku,
            PriceCents: product.PriceCents,
            Currency: product.Currency,
            IsActive: product.IsActive,
            CategoryName: product.Category?.Name ?? string.Empty,
            CreatedAtUtc: product.CreatedAtUtc);

    public static IReadOnlyList<ProductResponse> ToResponseList(IEnumerable<Product> products) =>
        products.Select(ToResponse).ToList();
}
