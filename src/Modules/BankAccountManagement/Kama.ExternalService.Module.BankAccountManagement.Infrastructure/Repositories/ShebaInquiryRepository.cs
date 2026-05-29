using Kama.Domain;
using Kama.ExternalService.Module.CentralBank.ShebaInquiry.Shared;
using Kama.ExternalService.Module.BankAccountManagement.Domain.ShebaInquiry;
using Kama.ExternalService.Module.BankAccountManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using CentralBankAccountOwnerType = Kama.ExternalService.Module.CentralBank.ShebaInquiry.Shared.AccountOwnerType;
using DomainAccountOwnerType = Kama.ExternalService.Module.BankAccountManagement.Domain.ShebaInquiry.AccountOwnerType;

namespace Kama.ExternalService.Module.BankAccountManagement.Infrastructure.Repositories;

internal sealed class ShebaInquiryRepository(
    BankAccountManagementDbContext dbContext,
    ICentralBankService centralBankService,
    IOptions<BankAccountManagementOptions> options,
    ILogger<ShebaInquiryRepository> logger) : IShebaInquiryRepository
{
    private readonly BankAccountManagementOptions _options = options.Value;

    public async Task<Result<ShebaInquiryEntity>> GetAsync(
        string nationalId,
        string shebaId,
        CancellationToken cancellationToken)
    {
        //string cacheKey = GenerateCacheKey(accountOwnerType, nationalId, legalId, shebaId);

        // 1. Check memory cache
        //if (cache.TryGetValue(cacheKey, out ShebaInquiryEntity? cachedEntity) && cachedEntity is not null)
        //{
        //    logger.LogDebug("Cache hit for {CacheKey}", cacheKey);
        //    return Result.Success(cachedEntity);
        //}

        // 2. Check database
        ShebaInquiryEntity? dbEntity = await FindInDatabaseAsync(
            nationalId, shebaId, cancellationToken);

        if (dbEntity is not null)
        {
            //cache.Set(cacheKey, dbEntity, CacheDuration);
            //logger.LogDebug("Database hit for {CacheKey}", cacheKey);
            return Result.Success(dbEntity);
        }

        // 3. Call Central Bank API
        Result<ShebaInquiryResult> apiResult = await centralBankService.CustomerHasShebaIdAsync(
            CentralBankAccountOwnerType.RealPerson,
            nationalId,
            null,
            shebaId,
            cancellationToken);

        if (!apiResult.IsSuccess)
        {
            return Result.Failure<ShebaInquiryEntity>(apiResult.Error);
        }

        // 4. Save to database (both valid and invalid results)
        ShebaInquiryEntity entity = CreateEntity(
            nationalId, shebaId, apiResult.Data);

        dbContext.ShebaInquiries.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Saved ShebaInquiry for NationalId: {NationalId}, ShebaId: {ShebaId}, IsValid: {IsValid}",
            nationalId, shebaId, entity.IsValid);

        // 5. Update cache
        //cache.Set(cacheKey, entity, CacheDuration);

        return Result.Success(entity);
    }

    public async Task<Result<List<ShebaInquiryEntity>>> GetListAsync(
        List<ShebaInquiryRequest> requests,
        CancellationToken cancellationToken)
    {
        List<ShebaInquiryEntity> results = [];

        List<ShebaInquiryEntity> fetchedEntities = await FetchFromApiInParallelAsync(
                requests, cancellationToken);

        results.AddRange(fetchedEntities);

        return Result.Success(results);
    }

    private static string GenerateLookupKey(string nationalId, string shebaId) =>
        $"{nationalId}:{shebaId}";

    private async Task<List<ShebaInquiryEntity>> FetchFromApiInParallelAsync(
        List<ShebaInquiryRequest> requests,
        CancellationToken cancellationToken)
    {
        List<ShebaInquiryEntity> results = [];
        List<ShebaInquiryEntity> entitiesToSave = [];
        int failedRequestsCount = 0;

        using SemaphoreSlim semaphore = new(_options.MaxParallelRequests);

        var tasks = requests.Select(async request =>
        {
            await semaphore.WaitAsync(cancellationToken);
            try
            {
                Result<ShebaInquiryResult> apiResult = default!;

                for (int attempt = 1; attempt <= _options.MaxRetryAttempts; attempt++)
                {
                    apiResult = await centralBankService.CustomerHasShebaIdAsync(
                        CentralBankAccountOwnerType.RealPerson,
                        request.NationalId,
                        null,
                        request.ShebaId,
                        cancellationToken);

                    if (apiResult.IsSuccess)
                    {
                        break;
                    }

                    logger.LogWarning(
                        "API call failed (Attempt {Attempt}/{MaxAttempts}) for NationalId: {NationalId}, ShebaId: {ShebaId}, Error: {Error}",
                        attempt, _options.MaxRetryAttempts, request.NationalId, request.ShebaId, apiResult.Error.Description);

                    if (attempt < _options.MaxRetryAttempts)
                    {
                        await Task.Delay(TimeSpan.FromMilliseconds(_options.RetryDelayMilliseconds) * attempt, cancellationToken);
                    }
                }

                // Create entity regardless of success/failure to save ErrorCode
                ShebaInquiryEntity entity = CreateEntity(
                    request.NationalId,
                    request.ShebaId,
                    apiResult.Data);

                if (!apiResult.IsSuccess)
                {
                    Interlocked.Increment(ref failedRequestsCount);
                    logger.LogError(
                        "API call failed after {MaxAttempts} attempts for NationalId: {NationalId}, ShebaId: {ShebaId}, ErrorCode: {ErrorCode}",
                        _options.MaxRetryAttempts, request.NationalId, request.ShebaId, apiResult.Data?.ErrorCode);
                }

                return entity;
            }
            catch (Exception ex)
            {
                Interlocked.Increment(ref failedRequestsCount);
                logger.LogError(ex,
                    "Exception during API call for NationalId: {NationalId}, ShebaId: {ShebaId}",
                    request.NationalId, request.ShebaId);
                return null;
            }
            finally
            {
                semaphore.Release();
            }
        }).ToList();

        ShebaInquiryEntity?[] completedTasks = await Task.WhenAll(tasks);

        foreach (ShebaInquiryEntity? entity in completedTasks)
        {
            if (entity is null)
            {
                continue;
            }

            results.Add(entity);

            //string cacheKey = GenerateCacheKey(
            //    entity.AccountOwnerType, entity.NationalId, entity.LegalId, entity.ShebaId);
            //cache.Set(cacheKey, entity, CacheDuration);

            entitiesToSave.Add(entity);
        }

        // Save all entities to database (both valid and invalid)
        if (entitiesToSave.Count > 0)
        {
            dbContext.ShebaInquiries.AddRange(entitiesToSave);
            await dbContext.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Saved {Count} ShebaInquiry records (Valid: {ValidCount}, Invalid: {InvalidCount})",
                entitiesToSave.Count,
                entitiesToSave.Count(e => e.IsValid),
                entitiesToSave.Count(e => !e.IsValid));
        }

        if (failedRequestsCount > 0)
        {
            logger.LogWarning("Total failed requests: {FailedCount} out of {TotalCount}",
                failedRequestsCount, requests.Count);
        }

        return results;
    }

    private async Task<ShebaInquiryEntity?> FindInDatabaseAsync(
        string nationalId,
        string shebaId,
        CancellationToken cancellationToken)
    {
        return await dbContext.ShebaInquiries
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.ShebaId == shebaId &&
                x.NationalId == nationalId,
                cancellationToken);
    }

    private static ShebaInquiryEntity CreateEntity(
        string nationalId,
        string shebaId,
        ShebaInquiryResult result)
    {
        if (result is null)
        {
            return new ShebaInquiryEntity
            {
                Id = Guid.NewGuid(),
                NationalId = nationalId,
                ShebaId = shebaId,
                IsValid = false,
                XTraceId = "0",
                ErrorCode = 500,
                ErrorDescription = "پاسخی از وب سرویس دریافت نشد.",
                InquiryDate = DateTime.UtcNow
            };
        }

        return new ShebaInquiryEntity
        {
            Id = Guid.NewGuid(),
            NationalId = nationalId,
            ShebaId = shebaId,
            IsValid = result.IsValid,
            XTraceId = result.XTraceId,
            ErrorCode = result.ErrorCode,
            ErrorDescription = result.ErrorDescription,
            InquiryDate = DateTime.UtcNow
        };
    }

    private static string GenerateCacheKey(
        DomainAccountOwnerType accountOwnerType,
        string nationalId,
        string? legalId,
        string shebaId)
    {
        string identifier = accountOwnerType == DomainAccountOwnerType.RealPerson
            ? nationalId
            : legalId ?? string.Empty;

        return $"sheba:{accountOwnerType}:{identifier}:{shebaId}";
    }

    private static CentralBankAccountOwnerType MapToCentralBankAccountOwnerType(DomainAccountOwnerType domainType)
    {
        return domainType switch
        {
            DomainAccountOwnerType.RealPerson => CentralBankAccountOwnerType.RealPerson,
            DomainAccountOwnerType.LegalPerson => CentralBankAccountOwnerType.LegalPerson,
            _ => throw new ArgumentOutOfRangeException(nameof(domainType))
        };
    }
}
