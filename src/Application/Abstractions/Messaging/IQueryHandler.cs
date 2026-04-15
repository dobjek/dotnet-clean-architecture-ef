using Application.Common.Error;
using NanoMediator;

namespace Application.Abstractions.Messaging;

/// <summary>
/// Handler for queries that return <see cref="Result{TResponse}"/>.
/// </summary>
public interface IQueryHandler<in TQuery, TResponse>
    : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>
{ }
