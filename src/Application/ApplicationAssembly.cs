using System.Reflection;

namespace Application;

/// <summary>
/// Assembly marker for the Application layer.
/// Used by NanoMediator and FluentValidation for assembly scanning.
/// </summary>
public static class ApplicationAssembly
{
    public static readonly Assembly Instance = typeof(ApplicationAssembly).Assembly;
}
