namespace Application.Products;

/// <summary>
/// Public-facing DTO for a product. Hides internal DB IDs.
/// </summary>
public sealed record ProductResponse(
    Guid PublicId,
    string Name,
    string? Description,
    string? Sku,
    int PriceCents,
    string Currency,
    bool IsActive,
    string CategoryName,
    DateTime CreatedAtUtc);
