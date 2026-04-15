using System.Text.Json;
using Application.Common.Error;

namespace Application.Tests.Common;

[TestClass]
public class ResultTests
{
    [TestMethod]
    public void Success_HasCorrectProperties()
    {
        var result = Result.Success("TestAction", "All good");

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(Error.None, result.Error);
        Assert.AreEqual("TestAction", result.Action);
        Assert.AreEqual("All good", result.StatusMessage);
    }

    [TestMethod]
    public void Failure_HasCorrectError()
    {
        var error = Error.NotFound("Item not found");
        var result = Result.Failure(error, "LookupAction", "Failed");

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(Code.E404NotFound, result.Error.Code);
        Assert.AreEqual("Item not found", result.Error.Description);
        Assert.AreEqual(ErrorType.NotFound, result.Error.Type);
        Assert.AreEqual("LookupAction", result.Action);
    }

    [TestMethod]
    public void SuccessOfT_ContainsValue()
    {
        var result = Result.Success<string>("hello", "Created", "Done");

        Assert.IsTrue(result.IsSuccess);
        Assert.IsTrue(result.HasValue);
        Assert.AreEqual("hello", result.Value);
    }

    [TestMethod]
    public void FailureOfT_HasNoValue()
    {
        var error = Error.BadRequest("Invalid input");
        var result = Result.Failure<string>(error);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsFalse(result.HasValue);
        Assert.IsNull(result.Value);
        Assert.AreEqual(Code.E400BadRequest, result.Error.Code);
    }

    [TestMethod]
    public void ValidationFailure_WithFieldErrors()
    {
        var fieldErrors = new Dictionary<string, string[]>
        {
            ["Name"] = ["Name is required."],
            ["Email"] = ["Email is invalid.", "Email is too long."],
        };
        var error = Error.Validation("Validation failed", fieldErrors);
        var result = Result<string>.ValidationFailure(error);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsNotNull(result.Error.FieldErrors);
        Assert.AreEqual(2, result.Error.FieldErrors!.Count);
        Assert.AreEqual("Name is required.", result.Error.FieldErrors["Name"][0]);
        Assert.AreEqual(2, result.Error.FieldErrors["Email"].Length);
    }

    [TestMethod]
    public void JsonRoundTrip_PreservesResultState()
    {
        var original = Result.Success("test-value", "Created", "Item created");

        var json = JsonSerializer.Serialize(original, Result<string>.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Result<string>>(json, Result<string>.SerializerOptions);

        Assert.IsNotNull(deserialized);
        Assert.IsTrue(deserialized!.IsSuccess);
        Assert.AreEqual("test-value", deserialized.Value);
        Assert.AreEqual("Created", deserialized.Action);
        Assert.AreEqual("Item created", deserialized.StatusMessage);
    }

    [TestMethod]
    public void Constructor_SuccessWithError_ThrowsArgumentException()
    {
        var error = Error.NotFound("bad");

        Assert.ThrowsException<ArgumentException>(() =>
            new Result(true, error));
    }

    [TestMethod]
    public void Constructor_FailureWithNoneError_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Result(false, Error.None));
    }
}
