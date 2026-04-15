using System.Text.Json.Serialization;

namespace Application.Common.Error;

/// <summary>
/// Defines all possible error codes (aligned with HTTP status codes).
/// </summary>
public enum Code
{
    E200Success = 200,

    E400BadRequest = 400,
    E401Unauthorized = 401,
    E403Forbidden = 403,
    E404NotFound = 404,
    E408RequestTimeout = 408,
    E409Conflict = 409,

    E500InternalServerError = 500,
    E503ServiceUnavailable = 503,
}

/// <summary>
/// Represents an application error with a code, description, and type.
/// Supports optional field-level errors for validation scenarios.
/// </summary>
public record Error
{
    public static readonly Error None = new(Code.E200Success, string.Empty, ErrorType.None);

    [JsonConstructor]
    public Error(
        Code code,
        string description,
        ErrorType type,
        IReadOnlyDictionary<string, string[]>? fieldErrors = null,
        List<string>? generalErrors = null,
        Exception? exception = null)
    {
        Code = code;
        Description = description;
        Type = type;
        Exception = exception;
        FieldErrors = fieldErrors;
        GeneralErrors = generalErrors;
    }

    public Code Code { get; }
    public string Description { get; }
    public ErrorType Type { get; }
    public Exception? Exception { get; }

    /// <summary>
    /// Optional per-field validation errors (e.g., { "Name": ["Required"], "Email": ["Invalid"] }).
    /// </summary>
    public IReadOnlyDictionary<string, string[]>? FieldErrors { get; init; }

    /// <summary>
    /// Optional list of general (non-field) error messages.
    /// </summary>
    public List<string>? GeneralErrors { get; init; }

    /// <summary>Attach/replace field errors on an existing Error.</summary>
    public Error WithFieldErrors(IReadOnlyDictionary<string, string[]>? fieldErrors)
        => this with { FieldErrors = fieldErrors };

    // ---------- Factory helpers ----------

    public static Error BadRequest(string description, IReadOnlyDictionary<string, string[]>? fieldErrors = null) =>
        new(Code.E400BadRequest, description, ErrorType.Validation, fieldErrors: fieldErrors);

    public static Error Validation(string description, IReadOnlyDictionary<string, string[]>? fieldErrors = null) =>
        new(Code.E400BadRequest, description, ErrorType.Validation, fieldErrors: fieldErrors);

    public static Error NotFound(string description) =>
        new(Code.E404NotFound, description, ErrorType.NotFound);

    public static Error Conflict(string description) =>
        new(Code.E409Conflict, description, ErrorType.Conflict);

    public static Error Unauthorized(string description) =>
        new(Code.E401Unauthorized, description, ErrorType.Unauthorized);

    public static Error Forbidden(string description) =>
        new(Code.E403Forbidden, description, ErrorType.Unauthorized);

    public static Error InternalError(string description) =>
        new(Code.E500InternalServerError, description, ErrorType.Problem);

    public static Error Failure(string description) =>
        new(Code.E500InternalServerError, description, ErrorType.Failure);

    public static Error FromException(Exception ex) =>
        new(Code.E500InternalServerError, ex.Message, ErrorType.Problem, exception: ex);

    public static Error ServiceUnavailable(string description) =>
        new(Code.E503ServiceUnavailable, description, ErrorType.Problem);

    public override string ToString() => $"{Code}: {Description}";
}
