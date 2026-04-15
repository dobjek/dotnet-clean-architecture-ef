using Application.Common.Behaviors;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NanoMediator;

namespace Application;

/// <summary>
/// Registers Application layer services: NanoMediator (CQRS), FluentValidation, and pipeline behaviors.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // NanoMediator: scan Application assembly for all IRequestHandler<,> implementations.
        services.AddNanoMediator(ApplicationAssembly.Instance);

        // FluentValidation: scan Application assembly for all AbstractValidator<T> implementations.
        services.AddValidatorsFromAssembly(ApplicationAssembly.Instance);

        // Pipeline behaviors: validation runs before every command/query handler.
        services.AddPipelineBehavior(typeof(ValidationBehavior<,>));

        return services;
    }
}
