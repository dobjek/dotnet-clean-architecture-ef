using Application.Abstractions.Messaging;

namespace Application.Products.GetById;

/// <summary>
/// Query to retrieve a single product by its public GUID.
/// </summary>
public sealed record GetProductByIdQuery(Guid PublicId) : IQuery<ProductResponse>;
