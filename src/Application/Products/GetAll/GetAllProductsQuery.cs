using Application.Abstractions.Messaging;

namespace Application.Products.GetAll;

/// <summary>
/// Query to retrieve all products.
/// </summary>
public sealed record GetAllProductsQuery : IQuery<IReadOnlyList<ProductResponse>>;
