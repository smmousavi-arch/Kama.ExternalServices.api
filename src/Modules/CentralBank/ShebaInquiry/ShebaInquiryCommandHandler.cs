using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.CentralBank.ShebaInquiry.Shared;

namespace Kama.ExternalService.Module.CentralBank.ShebaInquiry;

internal sealed class ShebaInquiryCommandHandler(ICentralBankService centralBankService)
    : ICommandHandler<ShebaInquiryCommand, ShebaInquiryResponse>
{
    public async Task<Result<ShebaInquiryResponse>> Handle(
        ShebaInquiryCommand request,
        CancellationToken cancellationToken)
    {
        Result<ShebaInquiryResult> result = await centralBankService.CustomerHasShebaIdAsync(
            accountOwnerType: AccountOwnerType.RealPerson,
            nationalId: request.NationalCode,
            legalId: null,
            shebaId: request.ShebaId,
            cancellationToken: cancellationToken);

        if (!result.IsSuccess)
        {
            ShebaInquiryResponse errorResponse = new()
            {
                IsValid = false,
                XTraceId = result.Data?.XTraceId,
                StatusCode = result.Data?.StatusCode ?? 500,
                Message = result.Data?.Message,
                ErrorCode = result.Data?.ErrorCode,
                ErrorDescription = result.Data?.ErrorDescription ?? result.Error.Description
            };

            return Result.Failure(errorResponse, result.Error);
        }

        ShebaInquiryResponse response = new()
        {
            IsValid = result.Data.IsValid,
            XTraceId = result.Data.XTraceId,
            StatusCode = result.Data.StatusCode,
            Message = result.Data.Message,
            ErrorCode = result.Data.ErrorCode,
            ErrorDescription = result.Data.ErrorDescription
        };

        return Result.Success(response);
    }
}
