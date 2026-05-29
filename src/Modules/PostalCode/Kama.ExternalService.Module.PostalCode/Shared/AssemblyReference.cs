using System.Reflection;

namespace Kama.ExternalService.Module.PostalCode.Shared;

public static class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
