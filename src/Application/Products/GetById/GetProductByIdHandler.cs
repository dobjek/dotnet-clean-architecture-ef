using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Common.Error;
using Microsoft.Extensions.Logging;

namespace Application.Products.GetById;

/// <summary>
/// Handles <see cref="GetProductByIdQuery"/> by looking up a product by public GUID.
/// Returns <see cref="Error.NotFound"/> when the product does not exist.
/// </summary>
public sealed class GetProductByIdHandler(
    IProductRepository repository,
    ILogger<GetProductByIdHandler> logger)
    : IQueryHandler<GetProductByIdQuery, ProductResponse>
{
    public async Task<Result<ProductResponse>> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var product = await repository.GetByPublicIdAsync(request.PublicId, cancellationToken);

            if (product is null)
            {
                logger.LogWarning("Product {PublicId} not found", request.PublicId);
                return Result.Failure<ProductResponse>(
                    Error.NotFound($"Product with ID '{request.PublicId}' was not found."));
            }

            return Result.Success(ProductMappings.ToResponse(product));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to retrieve product {PublicId}", request.PublicId);
            return Result.Failure<ProductResponse>(Error.FromException(ex));
        }
    }
}
