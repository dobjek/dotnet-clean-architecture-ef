using Application.Common.Error;

namespace Api.Extensions;

/// <summary>
/// Maps <see cref="Result{T}"/> and <see cref="Result"/> to ASP.NET Core <see cref="IResult"/>
/// using RFC 9457 ProblemDetails for failures.
/// </summary>
public static class ApiResultHelper
{
    /// <summary>
    /// When true, error responses include full exception details (stack traces, inner exceptions).
    /// Set once at startup based on the hosting environment.
    /// </summary>
    public static bool AllowFullErrorDetails { get; set; }

    /// <summary>
    /// Call once in Program.cs after building the app to configure error detail visibility.
    /// Development/Local environments show full details; production does not.
    /// </summary>
    public static void Configure(IHostEnvironment environment)
    {
        AllowFullErrorDetails = environment.IsDevelopment();
    }

    /// <summary>
    /// Maps a generic <see cref="Result{T}"/> to an HTTP response:
    /// success with value returns 200 + body; failure returns ProblemDetails.
    /// </summary>
    public static IResult ToApiResult<T>(Result<T> result) where T : class
    {
        if (result.IsSuccess)
            return result.HasValue ? Results.Ok(result.Value!) : Results.Ok();

        return ToProblemResult(result.Error);
    }

    /// <summary>
    /// Maps a non-generic <see cref="Result"/> to an HTTP response.
    /// </summary>
    public static IResult ToApiResult(Result result) =>
        result.IsSuccess ? Results.Ok() : ToProblemResult(result.Error);

    /// <summary>
    /// Maps an <see cref="Error"/> directly to a ProblemDetails response.
    /// </summary>
    public static IResult FromError(Error error) =>
        ToProblemResult(error);

    // ------------------------------------------------------------------

    private static IResult ToProblemResult(Error error)
    {
        var status = (int)error.Code;

        var title = error.Code switch
        {
            Code.E400BadRequest => "Bad Request",
            Code.E401Unauthorized => "Unauthorized",
            Code.E403Forbidden => "Forbidden",
            Code.E404NotFound => "Not Found",
            Code.E409Conflict => "Conflict",
            Code.E500InternalServerError => "Internal Server Error",
            Code.E503ServiceUnavailable => "Service Unavailable",
            _ => "Error",
        };

        var type = $"https://httpstatuses.io/{status}";

        var extensions = new Dictionary<string, object?>
        {
            ["errorCode"] = error.Code.ToString(),
            ["errorType"] = error.Type,
        };

        if (AllowFullErrorDetails && error.Exception is not null)
        {
            extensions["stackTrace"] = error.Exception.StackTrace;
            if (error.Exception.InnerException is not null)
                extensions["innerException"] = error.Exception.InnerException.Message;
        }

        if (error.FieldErrors is { Count: > 0 } || error.GeneralErrors is { Count: > 0 })
        {
            extensions["errors"] = new
            {
                fieldErrors = error.FieldErrors,
                general = error.GeneralErrors,
            };
        }

        return Results.Problem(
            statusCode: status,
            title: title,
            type: type,
            detail: AllowFullErrorDetails && error.Exception is not null
                ? $"{error.Description}\n\n[{error.Exception.GetType().Name}] {error.Exception.Message}"
                : error.Description,
            extensions: extensions);
    }
}
