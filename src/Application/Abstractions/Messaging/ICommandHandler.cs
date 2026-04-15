using Application.Common.Error;
using NanoMediator;

namespace Application.Abstractions.Messaging;

/// <summary>
/// Handler for commands that return a non-generic <see cref="Result"/>.
/// </summary>
public interface ICommandHandler<in TCommand>
    : IRequestHandler<TCommand, Result>
    where TCommand : ICommand
{ }

/// <summary>
/// Handler for commands that return <see cref="Result{TResponse}"/>.
/// </summary>
public interface ICommandHandler<in TCommand, TResponse>
    : IRequestHandler<TCommand, Result<TResponse>>
    where TCommand : ICommand<TResponse>
{ }
