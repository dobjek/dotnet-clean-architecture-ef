using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Common.Error;
using Microsoft.Extensions.Logging;

namespace Application.Products.GetAll;

/// <summary>
/// Handles <see cref="GetAllProductsQuery"/> by returning all products from the repository.
/// </summary>
public sealed class GetAllProductsHandler(
    IProductRepository repository,
    ILogger<GetAllProductsHandler> logger)
    : IQueryHandler<GetAllProductsQuery, IReadOnlyList<ProductResponse>>
{
    public async Task<Result<IReadOnlyList<ProductResponse>>> Handle(
        GetAllProductsQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var products = await repository.GetAllAsync(cancellationToken);
            var response = ProductMappings.ToResponseList(products);

            logger.LogDebug("Retrieved {Count} products", response.Count);

            return Result.Success<IReadOnlyList<ProductResponse>>(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to retrieve products");
            return Result.Failure<IReadOnlyList<ProductResponse>>(Error.FromException(ex));
        }
    }
}
