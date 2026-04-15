namespace Api.Abstractions;

/// <summary>
/// Contract for auto-discovered Minimal API endpoint groups.
/// Implement this interface and your endpoints are registered automatically at startup.
/// </summary>
public interface IEndpoint
{
    /// <summary>
    /// Maps route handlers onto the given <paramref name="app"/> route builder.
    /// </summary>
    void MapEndpoint(IEndpointRouteBuilder app);
}
