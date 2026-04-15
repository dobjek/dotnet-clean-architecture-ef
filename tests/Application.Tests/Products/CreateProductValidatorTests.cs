using Application.Products.Create;
using FluentValidation.TestHelper;

namespace Application.Tests.Products;

[TestClass]
public class CreateProductValidatorTests
{
    private CreateProductCommandValidator _validator = null!;

    [TestInitialize]
    public void Setup()
    {
        _validator = new CreateProductCommandValidator();
    }

    [TestMethod]
    public void ValidCommand_PassesValidation()
    {
        var command = new CreateProductCommand(
            Name: "Widget",
            Description: "Nice widget",
            Sku: "WDG-01",
            PriceCents: 1000,
            Currency: "USD",
            CategoryId: 1);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [TestMethod]
    public void EmptyName_FailsValidation()
    {
        var command = new CreateProductCommand(
            Name: "",
            Description: null,
            Sku: null,
            PriceCents: 100,
            Currency: "USD",
            CategoryId: 1);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Name)
            .WithErrorMessage("Product name is required.");
    }

    [TestMethod]
    public void NegativePrice_FailsValidation()
    {
        var command = new CreateProductCommand(
            Name: "Widget",
            Description: null,
            Sku: null,
            PriceCents: -1,
            Currency: "USD",
            CategoryId: 1);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.PriceCents)
            .WithErrorMessage("Price must be zero or positive.");
    }

    [TestMethod]
    public void MultipleErrors_AllReturned()
    {
        var command = new CreateProductCommand(
            Name: "",
            Description: null,
            Sku: null,
            PriceCents: -5,
            Currency: "",
            CategoryId: 0);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Name);
        result.ShouldHaveValidationErrorFor(x => x.PriceCents);
        result.ShouldHaveValidationErrorFor(x => x.Currency);
        result.ShouldHaveValidationErrorFor(x => x.CategoryId);
        Assert.IsTrue(result.Errors.Count >= 4);
    }

    [TestMethod]
    public void ZeroPrice_PassesValidation()
    {
        var command = new CreateProductCommand(
            Name: "FreeItem",
            Description: null,
            Sku: null,
            PriceCents: 0,
            Currency: "USD",
            CategoryId: 1);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.PriceCents);
    }

    [TestMethod]
    public void InvalidCurrencyLength_FailsValidation()
    {
        var command = new CreateProductCommand(
            Name: "Widget",
            Description: null,
            Sku: null,
            PriceCents: 100,
            Currency: "US",
            CategoryId: 1);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Currency)
            .WithErrorMessage("Currency must be a 3-letter ISO 4217 code.");
    }

    [TestMethod]
    public void NameExceeds200Characters_FailsValidation()
    {
        var command = new CreateProductCommand(
            Name: new string('A', 201),
            Description: null,
            Sku: null,
            PriceCents: 100,
            Currency: "USD",
            CategoryId: 1);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Name)
            .WithErrorMessage("Product name must not exceed 200 characters.");
    }

    [TestMethod]
    public void SkuExceeds50Characters_FailsValidation()
    {
        var command = new CreateProductCommand(
            Name: "Widget",
            Description: null,
            Sku: new string('X', 51),
            PriceCents: 100,
            Currency: "USD",
            CategoryId: 1);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Sku)
            .WithErrorMessage("SKU must not exceed 50 characters.");
    }

    [TestMethod]
    public void NullSkuAndDescription_PassesValidation()
    {
        var command = new CreateProductCommand(
            Name: "Widget",
            Description: null,
            Sku: null,
            PriceCents: 100,
            Currency: "USD",
            CategoryId: 1);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
