using FluentValidation;
using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.IsManager.Shared;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.IsManager;

internal sealed record IsManagerQuery(string NationalCode) : IQuery<IsManagerResult>;

internal sealed class IsManagerQueryHandler(ISabteAsnadVaAmlakService service)
    : IQueryHandler<IsManagerQuery, IsManagerResult>
{
    public Task<Result<IsManagerResult>> Handle(IsManagerQuery request, CancellationToken cancellationToken) =>
        service.IsManagerAsync(request.NationalCode, cancellationToken);
}

internal sealed class IsManagerQueryValidator : AbstractValidator<IsManagerQuery>
{
    public IsManagerQueryValidator()
    {
        RuleFor(x => x.NationalCode)
            .NotEmpty()
            .WithMessage("شناسه ملی را وارد کنید.");
    }
}
