using Application.Common.Error;
using NanoMediator;

namespace Application.Abstractions.Messaging;

/// <summary>
/// Marker interface for queries that return <see cref="Result{TResponse}"/>.
/// </summary>
public interface IQuery<TResponse> : IRequest<Result<TResponse>> { }
