namespace Domain.Entities;

/// <summary>
/// Represents a product in the catalog.
/// </summary>
public class Product : BaseEntity
{
    /// <summary>
    /// Product name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Optional product description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Stock-keeping unit (unique per product, optional).
    /// </summary>
    public string? Sku { get; set; }

    /// <summary>
    /// Price in cents (avoids floating-point precision issues).
    /// </summary>
    public int PriceCents { get; set; }

    /// <summary>
    /// ISO 4217 currency code (e.g., "USD", "EUR").
    /// </summary>
    public string Currency { get; set; } = "USD";

    /// <summary>
    /// Whether the product is available for purchase.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Foreign key to <see cref="Category"/>.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Navigation property to the owning category.
    /// </summary>
    public Category Category { get; set; } = null!;
}
