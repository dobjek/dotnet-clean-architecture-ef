namespace Application.Common.Error;

/// <summary>
/// Categorizes the nature of an error for consistent API responses.
/// </summary>
public enum ErrorType
{
    None = -1,
    Failure = 0,
    Validation = 1,
    Problem = 2,
    NotFound = 3,
    Conflict = 4,
    Unauthorized = 5,
    BadRequest = 6,
    Timeout = 7,
}
