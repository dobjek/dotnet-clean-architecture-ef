using Application.Abstractions.Data;
using Application.Common.Error;
using Application.Products;
using Application.Products.Create;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace Application.Tests.Products;

[TestClass]
public class CreateProductHandlerTests
{
    private Mock<IProductRepository> _repositoryMock = null!;
    private Mock<ILogger<CreateProductHandler>> _loggerMock = null!;
    private CreateProductHandler _handler = null!;

    [TestInitialize]
    public void Setup()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _loggerMock = new Mock<ILogger<CreateProductHandler>>();
        _handler = new CreateProductHandler(_repositoryMock.Object, _loggerMock.Object);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_ReturnsSuccessWithProductResponse()
    {
        var command = new CreateProductCommand(
            Name: "Widget",
            Description: "A fine widget",
            Sku: "WDG-001",
            PriceCents: 1999,
            Currency: "USD",
            CategoryId: 1);

        var createdProduct = new Product
        {
            Id = 42,
            PublicId = Guid.NewGuid(),
            Name = "Widget",
            Description = "A fine widget",
            Sku = "WDG-001",
            PriceCents = 1999,
            Currency = "USD",
            IsActive = true,
            CategoryId = 1,
            Category = new Category { Id = 1, Name = "Gadgets" },
            CreatedAtUtc = DateTime.UtcNow,
        };

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdProduct);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.IsTrue(result.HasValue);
        Assert.AreEqual("Widget", result.Value!.Name);
        Assert.AreEqual(1999, result.Value.PriceCents);
        Assert.AreEqual("USD", result.Value.Currency);
        Assert.AreEqual("Gadgets", result.Value.CategoryName);
        Assert.AreEqual(createdProduct.PublicId, result.Value.PublicId);
    }

    [TestMethod]
    public async Task Handle_RepositoryThrows_ReturnsFailureResult()
    {
        var command = new CreateProductCommand(
            Name: "Broken",
            Description: null,
            Sku: null,
            PriceCents: 500,
            Currency: "EUR",
            CategoryId: 1);

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("DB connection failed"));

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(Code.E500InternalServerError, result.Error.Code);
        Assert.AreEqual(ErrorType.Problem, result.Error.Type);
        Assert.IsTrue(result.Error.Description.Contains("DB connection failed"));
    }

    [TestMethod]
    public async Task Handle_MapsCommandFieldsToProductEntity()
    {
        var command = new CreateProductCommand(
            Name: "Sensor",
            Description: "Temperature sensor",
            Sku: "SNS-T01",
            PriceCents: 4500,
            Currency: "GBP",
            CategoryId: 3);

        Product? capturedProduct = null;
        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Callback<Product, CancellationToken>((p, _) => capturedProduct = p)
            .ReturnsAsync((Product p, CancellationToken _) =>
            {
                p.Id = 1;
                p.PublicId = Guid.NewGuid();
                p.Category = new Category { Id = 3, Name = "Sensors" };
                return p;
            });

        await _handler.Handle(command, CancellationToken.None);

        Assert.IsNotNull(capturedProduct);
        Assert.AreEqual("Sensor", capturedProduct!.Name);
        Assert.AreEqual("Temperature sensor", capturedProduct.Description);
        Assert.AreEqual("SNS-T01", capturedProduct.Sku);
        Assert.AreEqual(4500, capturedProduct.PriceCents);
        Assert.AreEqual("GBP", capturedProduct.Currency);
        Assert.AreEqual(3, capturedProduct.CategoryId);
    }
}
