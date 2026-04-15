using System.Reflection;

namespace Domain;

/// <summary>
/// Assembly marker for the Domain layer.
/// </summary>
public static class DomainAssembly
{
    public static readonly Assembly Instance = typeof(DomainAssembly).Assembly;
}
