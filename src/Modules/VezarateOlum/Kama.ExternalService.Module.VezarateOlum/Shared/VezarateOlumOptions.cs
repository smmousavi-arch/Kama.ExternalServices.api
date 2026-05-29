namespace Kama.ExternalService.Module.VezarateOlum.Shared;

internal sealed class VezarateOlumOptions
{
    public static string SectionName => "VezarateOlum";

    public string BaseUrl { get; set; } = "";

    public string Username { get; set; } = "";

    public string Password { get; set; } = "";

    public bool UseFakeData { get; set; }
}
