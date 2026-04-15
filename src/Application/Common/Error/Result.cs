using System.Text.Json;
using System.Text.Json.Serialization;

namespace Application.Common.Error;

/// <summary>
/// Represents the outcome of an operation: success or failure with a structured error.
/// All handlers return <see cref="Result"/> or <see cref="Result{TValue}"/> — never throw.
/// </summary>
public class Result
{
    [JsonConstructor]
    public Result(bool isSuccess, Error error, string action = "", string statusMessage = "")
    {
        if (isSuccess && error != Error.None || !isSuccess && error == Error.None)
            throw new ArgumentException("Invalid error", nameof(error));

        IsSuccess = isSuccess;
        Error = error;
        Action = action;
        StatusMessage = statusMessage;
    }

    public bool IsSuccess { get; }
    public Error Error { get; }

    /// <summary>
    /// Represents the action type or message category (e.g., "ProductCreated").
    /// </summary>
    public string Action { get; }

    /// <summary>
    /// A human-readable status message.
    /// </summary>
    public string StatusMessage { get; }

    public static Result Success(string action = "", string statusMessage = "Success") =>
        new(true, Error.None, action, statusMessage);

    public static Result<TValue> Failure<TValue>(Error error, string action = "", string statusMessage = "Failure") =>
        new(default!, false, error, action, statusMessage);

    public static Result<TValue> Success<TValue>(TValue value, string action = "", string statusMessage = "Success") =>
        new(value, true, Error.None, action, statusMessage);

    public static Result Failure(Error error, string action = "", string statusMessage = "Failure") =>
        new(false, error, action, statusMessage);
}

/// <summary>
/// Typed result that may contain a success value or an error.
/// </summary>
public class Result<TValue> : Result
{
    public static readonly JsonSerializerOptions SerializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNameCaseInsensitive = true,
    };

    private readonly TValue? _value;

    [JsonConstructor]
    public Result(TValue? value, bool isSuccess, Error error, string action = "", string statusMessage = "")
        : base(isSuccess, error, action, statusMessage)
    {
        _value = value;
    }

    /// <summary>
    /// The value contained in the result. Can be present even in failure cases.
    /// </summary>
    public TValue? Value => _value;

    /// <summary>
    /// Indicates whether the result contains a non-null value.
    /// </summary>
    public bool HasValue => _value is not null;

    public static Result<TValue> ValidationFailure(Error error) =>
        new(default!, false, error);
}
