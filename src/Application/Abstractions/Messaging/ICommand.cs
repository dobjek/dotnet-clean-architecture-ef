using Application.Common.Error;
using NanoMediator;

namespace Application.Abstractions.Messaging;

/// <summary>
/// Marker interface for commands that return a non-generic <see cref="Result"/>.
/// </summary>
public interface ICommand : IRequest<Result>, IBaseCommand { }

/// <summary>
/// Marker interface for commands that return <see cref="Result{TResponse}"/>.
/// </summary>
public interface ICommand<TResponse> : IRequest<Result<TResponse>>, IBaseCommand { }

/// <summary>
/// Non-generic base for command identification in pipeline behaviors.
/// </summary>
public interface IBaseCommand { }
