using System.Reflection;

namespace Kama.ExternalIntegration.Abstractions;

public static class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
