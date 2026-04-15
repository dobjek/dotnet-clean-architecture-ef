using Application.Common.Error;

namespace Application.Tests.Common;

[TestClass]
public class ErrorTests
{
    [TestMethod]
    public void BadRequest_ReturnsCorrectCodeAndType()
    {
        var error = Error.BadRequest("bad input");

        Assert.AreEqual(Code.E400BadRequest, error.Code);
        Assert.AreEqual(ErrorType.Validation, error.Type);
        Assert.AreEqual("bad input", error.Description);
    }

    [TestMethod]
    public void Validation_ReturnsCorrectCodeAndType()
    {
        var error = Error.Validation("invalid fields");

        Assert.AreEqual(Code.E400BadRequest, error.Code);
        Assert.AreEqual(ErrorType.Validation, error.Type);
    }

    [TestMethod]
    public void NotFound_ReturnsCorrectCodeAndType()
    {
        var error = Error.NotFound("not found");

        Assert.AreEqual(Code.E404NotFound, error.Code);
        Assert.AreEqual(ErrorType.NotFound, error.Type);
    }

    [TestMethod]
    public void Conflict_ReturnsCorrectCodeAndType()
    {
        var error = Error.Conflict("duplicate");

        Assert.AreEqual(Code.E409Conflict, error.Code);
        Assert.AreEqual(ErrorType.Conflict, error.Type);
    }

    [TestMethod]
    public void Unauthorized_ReturnsCorrectCodeAndType()
    {
        var error = Error.Unauthorized("no access");

        Assert.AreEqual(Code.E401Unauthorized, error.Code);
        Assert.AreEqual(ErrorType.Unauthorized, error.Type);
    }

    [TestMethod]
    public void Forbidden_ReturnsCorrectCodeAndType()
    {
        var error = Error.Forbidden("denied");

        Assert.AreEqual(Code.E403Forbidden, error.Code);
        Assert.AreEqual(ErrorType.Unauthorized, error.Type);
    }

    [TestMethod]
    public void InternalError_ReturnsCorrectCodeAndType()
    {
        var error = Error.InternalError("server broke");

        Assert.AreEqual(Code.E500InternalServerError, error.Code);
        Assert.AreEqual(ErrorType.Problem, error.Type);
    }

    [TestMethod]
    public void Failure_ReturnsCorrectCodeAndType()
    {
        var error = Error.Failure("something failed");

        Assert.AreEqual(Code.E500InternalServerError, error.Code);
        Assert.AreEqual(ErrorType.Failure, error.Type);
    }

    [TestMethod]
    public void FromException_CapturesExceptionMessage()
    {
        var ex = new InvalidOperationException("boom");
        var error = Error.FromException(ex);

        Assert.AreEqual(Code.E500InternalServerError, error.Code);
        Assert.AreEqual(ErrorType.Problem, error.Type);
        Assert.AreEqual("boom", error.Description);
        Assert.AreSame(ex, error.Exception);
    }

    [TestMethod]
    public void ServiceUnavailable_ReturnsCorrectCodeAndType()
    {
        var error = Error.ServiceUnavailable("down for maintenance");

        Assert.AreEqual(Code.E503ServiceUnavailable, error.Code);
        Assert.AreEqual(ErrorType.Problem, error.Type);
    }

    [TestMethod]
    public void WithFieldErrors_CreatesNewInstanceWithErrors()
    {
        var original = Error.BadRequest("validation");
        var fieldErrors = new Dictionary<string, string[]>
        {
            ["Name"] = ["Required"],
        };

        var withErrors = original.WithFieldErrors(fieldErrors);

        Assert.IsNotNull(withErrors.FieldErrors);
        Assert.AreEqual(1, withErrors.FieldErrors!.Count);
        Assert.AreEqual("Required", withErrors.FieldErrors["Name"][0]);
        // Original is unchanged (record with-expression creates new instance)
        Assert.IsNull(original.FieldErrors);
    }

    [TestMethod]
    public void None_IsSuccessError()
    {
        Assert.AreEqual(Code.E200Success, Error.None.Code);
        Assert.AreEqual(ErrorType.None, Error.None.Type);
        Assert.AreEqual(string.Empty, Error.None.Description);
    }

    [TestMethod]
    public void ToString_FormatsCodeAndDescription()
    {
        var error = Error.NotFound("Product 42");

        Assert.AreEqual("E404NotFound: Product 42", error.ToString());
    }
}
