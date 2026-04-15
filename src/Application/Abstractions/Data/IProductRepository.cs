using Domain.Entities;

namespace Application.Abstractions.Data;

/// <summary>
/// Repository contract for <see cref="Product"/> persistence.
/// Defined in the Application layer; implemented in Infrastructure.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Returns all products with their categories.
    /// </summary>
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Returns a single product by its public GUID, or null if not found.
    /// </summary>
    Task<Product?> GetByPublicIdAsync(Guid publicId, CancellationToken ct = default);

    /// <summary>
    /// Persists a new product. The entity is returned with its generated Id and PublicId.
    /// </summary>
    Task<Product> CreateAsync(Product product, CancellationToken ct = default);
}
