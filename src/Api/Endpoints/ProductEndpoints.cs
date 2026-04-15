using Api.Abstractions;
using Api.Extensions;
using Application.Products;
using Application.Products.Create;
using Application.Products.GetAll;
using Application.Products.GetById;
using NanoMediator;

namespace Api.Endpoints;

/// <summary>
/// Minimal API endpoints for the Products resource.
/// Thin layer: parse request, dispatch command/query via <see cref="ISender"/>, map result.
/// </summary>
public class ProductEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products")
            .WithOpenApi();

        group.MapGet("/", GetAll)
            .WithName("GetAllProducts")
            .WithSummary("Retrieve all products")
            .Produces<IReadOnlyList<ProductResponse>>();

        group.MapGet("/{id:guid}", GetById)
            .WithName("GetProductById")
            .WithSummary("Retrieve a product by its public ID")
            .Produces<ProductResponse>()
            .ProducesProblem(404);

        group.MapPost("/", Create)
            .WithName("CreateProduct")
            .WithSummary("Create a new product")
            .Produces<ProductResponse>(201)
            .ProducesProblem(400);
    }

    private static async Task<IResult> GetAll(ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new GetAllProductsQuery(), ct);
        return ApiResultHelper.ToApiResult(result);
    }

    private static async Task<IResult> GetById(Guid id, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new GetProductByIdQuery(id), ct);
        return ApiResultHelper.ToApiResult(result);
    }

    private static async Task<IResult> Create(
        CreateProductCommand command,
        ISender sender,
        CancellationToken ct)
    {
        var result = await sender.Send(command, ct);

        if (result.IsSuccess && result.HasValue)
        {
            return Results.Created(
                $"/api/products/{result.Value!.PublicId}",
                result.Value);
        }

        return ApiResultHelper.ToApiResult(result);
    }
}
