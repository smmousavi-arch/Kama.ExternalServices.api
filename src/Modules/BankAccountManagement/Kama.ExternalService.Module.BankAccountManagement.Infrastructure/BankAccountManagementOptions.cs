namespace Kama.ExternalService.Module.BankAccountManagement.Infrastructure;

public sealed class BankAccountManagementOptions
{
    public const string SectionName = "BankAccountManagement";

    public string ConnectionString { get; set; } = string.Empty;

    public int MaxParallelRequests { get; set; } = 200;

    public int MaxRetryAttempts { get; set; } = 5;

    public int RetryDelayMilliseconds { get; set; } = 500;
}
