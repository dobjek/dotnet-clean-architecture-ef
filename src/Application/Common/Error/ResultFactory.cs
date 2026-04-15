using System.Reflection;

namespace Application.Common.Error;

/// <summary>
/// Reflection helper used by pipeline behaviors to create typed <see cref="Result{T}"/>
/// failure instances when the concrete TResponse is not known at compile time.
/// </summary>
internal static class ResultFactory
{
    /// <summary>
    /// Returns true when <paramref name="t"/> is <see cref="Result{T}"/> for some T.
    /// </summary>
    public static bool IsResultOfT(Type t) =>
        t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Result<>);

    /// <summary>
    /// Creates a <c>Result&lt;T&gt;.Failure(error)</c> via reflection so pipeline behaviors
    /// can short-circuit without knowing the concrete value type.
    /// </summary>
    public static TResponse FailureOf<TResponse>(Error error)
    {
        var wrapper = typeof(TResponse);
        if (!IsResultOfT(wrapper))
            throw new InvalidOperationException("TResponse must be Result<T>.");

        var inner = wrapper.GetGenericArguments()[0];

        var failureGeneric = typeof(Result)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(m => m.IsGenericMethodDefinition && m.Name == "Failure")
            .FirstOrDefault(m =>
            {
                var ps = m.GetParameters();
                return ps.Length >= 1 && ps[0].ParameterType == typeof(Error);
            });

        if (failureGeneric is null)
            throw new MissingMethodException("Could not locate Result.Failure<T>(Error, ...).");

        var closed = failureGeneric.MakeGenericMethod(inner);
        var result = closed.Invoke(null, [error, "", "Failure"]);
        return (TResponse)result!;
    }
}
