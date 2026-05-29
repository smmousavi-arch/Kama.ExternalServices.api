using Kama.ExternalService.Module.BankAccountManagement.Domain.ShebaInquiry;
using Kama.ExternalService.Module.BankAccountManagement.Infrastructure.Persistence;
using Kama.ExternalService.Module.BankAccountManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kama.ExternalService.Module.BankAccountManagement.Infrastructure;

public static class BankAccountManagementModule
{
    public static IServiceCollection AddBankAccountManagementModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<BankAccountManagementOptions>(
            configuration.GetSection(BankAccountManagementOptions.SectionName));

        string? connectionString = configuration
            .GetSection(BankAccountManagementOptions.SectionName)
            .Get<BankAccountManagementOptions>()?.ConnectionString;

        if (string.IsNullOrEmpty(connectionString))
        {
            connectionString = configuration.GetConnectionString("BankAccountManagement");
        }

        services.AddDbContext<BankAccountManagementDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(3);
            });
        });

        services.AddMemoryCache();

        services.AddScoped<IShebaInquiryRepository, ShebaInquiryRepository>();

        return services;
    }
}
