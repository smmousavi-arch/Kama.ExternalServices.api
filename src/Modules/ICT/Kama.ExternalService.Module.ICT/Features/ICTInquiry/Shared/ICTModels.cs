using System.Text.Json.Serialization;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

// ── Domain models returned from our API ─────────────────────────────────────

internal sealed class IctExcelLink
{
    public string FileName { get; set; } = "";
    public string Url { get; set; } = "";
    public byte[] ExcelData { get; set; } = [];
}

internal sealed class IctParticipateDaily
{
    public string ParticipantNationalId { get; set; } = "";
    public string ParticipantMobile { get; set; } = "";
    public string ParticipantName { get; set; } = "";
    public string ParticipantFamily { get; set; } = "";
    public List<IctParticipateDailyOrganizationPerson> OrganizationPerson { get; set; } = [];
    public List<IctParticipateDailyResult> Result { get; set; } = [];
    public DateTime? CreatedDate { get; set; }
    public string AnswerOrigin { get; set; } = "";
}

internal sealed class IctParticipateDailyOrganizationPerson
{
    public string OrganCode { get; set; } = "";
    public string OrganName { get; set; } = "";
    public string OrganizationUserId { get; set; } = "";
    public string PostId { get; set; } = "";
    public string NationalId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Family { get; set; } = "";
}

internal sealed class IctParticipateDailyResult
{
    public IctParticipateDailyQuestion? Question { get; set; }
    public IctParticipateDailyOption? Option { get; set; }
    public string Comment { get; set; } = "";
}

internal sealed class IctParticipateDailyQuestion
{
    public string QuestionId { get; set; } = "";
    public string Subject { get; set; } = "";
}

internal sealed class IctParticipateDailyOption
{
    public string Subject { get; set; } = "";
}

internal sealed class IctAddPersonResult
{
    public string Id { get; set; } = "";
    public string Code { get; set; } = "";
    public string Msg { get; set; } = "";
}

// ── Request models passed through commands ───────────────────────────────────

internal sealed class IctAddPerson
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string NationalCode { get; set; } = "";
    public long Code { get; set; }
    public string OrganName { get; set; } = "";
    public string OrganCode { get; set; } = "";
    public string? PostTitle { get; set; }
}

internal sealed class IctEditPerson
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? PostTitle { get; set; }
}

// ── External API response wrappers ───────────────────────────────────────────

internal sealed class IctTokenData
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = "";
}

internal sealed class IctExcelLinkData
{
    [JsonPropertyName("fileName")]
    public string FileName { get; set; } = "";
    [JsonPropertyName("url")]
    public string Url { get; set; } = "";
}

internal sealed class IctApiGatewayStatus
{
    [JsonPropertyName("statusCode")]
    public int StatusCode { get; set; }
    [JsonPropertyName("message")]
    public string Message { get; set; } = "";
}

internal sealed class IctApiGatewayResult<T>
{
    [JsonPropertyName("data")]
    public T? Data { get; set; }
    [JsonPropertyName("status")]
    public IctApiGatewayStatus? Status { get; set; }
}

internal sealed class IctApiGatewayResponse<T>
{
    [JsonPropertyName("result")]
    public IctApiGatewayResult<T>? Result { get; set; }
}
