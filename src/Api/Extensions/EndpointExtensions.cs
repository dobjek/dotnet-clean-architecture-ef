using System.Reflection;
using Api.Abstractions;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Api.Extensions;

/// <summary>
/// Discovers and registers all <see cref="IEndpoint"/> implementations, then maps them at startup.
/// </summary>
public static class EndpointExtensions
{
    /// <summary>
    /// Scans the given <paramref name="assembly"/> for all concrete <see cref="IEndpoint"/>
    /// implementations and registers them in DI as transient services.
    /// </summary>
    public static IServiceCollection AddEndpoints(this IServiceCollection services, Assembly assembly)
    {
        var descriptors = assembly
            .DefinedTypes
            .Where(type => type is { IsAbstract: false, IsInterface: false }
                           && type.IsAssignableTo(typeof(IEndpoint)))
            .Select(type => ServiceDescriptor.Transient(typeof(IEndpoint), type))
            .ToArray();

        services.TryAddEnumerable(descriptors);
        return services;
    }

    /// <summary>
    /// Resolves all registered <see cref="IEndpoint"/> instances and invokes
    /// <see cref="IEndpoint.MapEndpoint"/> on each one.
    /// </summary>
    public static IApplicationBuilder MapEndpoints(this WebApplication app)
    {
        var endpoints = app.Services.GetRequiredService<IEnumerable<IEndpoint>>();

        foreach (var endpoint in endpoints)
        {
            endpoint.MapEndpoint(app);
        }

        return app;
    }
}
