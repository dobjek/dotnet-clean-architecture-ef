namespace Domain.Entities;

/// <summary>
/// Represents a product category (e.g., Electronics, Clothing, Books).
/// </summary>
public class Category : BaseEntity
{
    /// <summary>
    /// Display name for the category.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Optional description of the category.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Navigation property: products belonging to this category.
    /// </summary>
    public ICollection<Product> Products { get; set; } = [];
}
