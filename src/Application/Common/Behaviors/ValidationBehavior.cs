using Application.Common.Error;
using FluentValidation;
using NanoMediator;

namespace Application.Common.Behaviors;

/// <summary>
/// Pipeline behavior that intercepts commands before they reach the handler,
/// validates them with FluentValidation, and short-circuits with a structured
/// <see cref="Result"/> failure when validation fails.
/// </summary>
public class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : class
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var validator = validators.FirstOrDefault();

        // No validator registered for this request type — pass through.
        if (validator is null)
            return await next();

        var (isValid, fieldErrors) = await ValidateAndExtractErrorsAsync(validator, request);

        if (!isValid)
        {
            var error = new Error.Error(
                Code.E400BadRequest,
                "One or more validation errors occurred.",
                ErrorType.Validation,
                fieldErrors);

            return ResultFactory.FailureOf<TResponse>(error);
        }

        return await next();
    }

    /// <summary>
    /// Runs FluentValidation and groups failures by property name into a field-error dictionary.
    /// </summary>
    private static async Task<(bool IsValid, IReadOnlyDictionary<string, string[]> FieldErrors)>
        ValidateAndExtractErrorsAsync(IValidator<TRequest> validator, TRequest instance)
    {
        var result = await validator.ValidateAsync(instance);

        if (result.IsValid)
            return (true, new Dictionary<string, string[]>());

        var fieldErrors = result.Errors
            .GroupBy(f => f.PropertyName ?? string.Empty)
            .ToDictionary(
                g => g.Key,
                g => g.Select(f => f.ErrorMessage).ToArray());

        return (false, fieldErrors);
    }
}
