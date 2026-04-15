using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Common.Error;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Application.Products.Create;

/// <summary>
/// Handles <see cref="CreateProductCommand"/> by persisting a new product and returning
/// its public representation. Never throws — all failures are returned as <see cref="Result{T}"/>.
/// </summary>
public sealed class CreateProductHandler(
    IProductRepository repository,
    ILogger<CreateProductHandler> logger)
    : ICommandHandler<CreateProductCommand, ProductResponse>
{
    public async Task<Result<ProductResponse>> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Sku = request.Sku,
                PriceCents = request.PriceCents,
                Currency = request.Currency,
                CategoryId = request.CategoryId,
            };

            var created = await repository.CreateAsync(product, cancellationToken);

            logger.LogInformation("Product {ProductId} created: {ProductName}",
                created.PublicId, created.Name);

            return Result.Success(ProductMappings.ToResponse(created));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create product {ProductName}", request.Name);
            return Result.Failure<ProductResponse>(Error.FromException(ex));
        }
    }
}
