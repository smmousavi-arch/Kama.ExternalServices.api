namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;

internal sealed class LegalPersonReviewRequest
{
    public string Address { get; set; } = "";
    public string? BudgetCode { get; set; }
    public DependentLPType DependentLgpType { get; set; }
    public string? EmailAddress { get; set; }
    public string NationalCode { get; set; } = "";
    public string? FaxNumber { get; set; }
    public string? InquiryNameCode { get; set; }
    public string? MobileNumber { get; set; }
    public string NameDescPE { get; set; } = "";
    public string PostCode { get; set; } = "";
    public string? ResultText { get; set; }
    public string RegisterDateSH { get; set; } = "";
    public string? RegisterDate { get; set; }
    public object? RegisterNumber { get; set; }
    public string TelNumber { get; set; } = "";
    public string UniqueRequestId { get; set; } = "";
    public string? WebSiteAddress { get; set; }

    public LegalPersonReviewField? TheCLPLegalPersonReviewField { get; set; }
    public NajaUnit? TheNajaUnit { get; set; }
    public LegalPersonReviewType? TheCLPILegalPersonReviewType { get; set; }
    public LegalPersonType? TheCLPILegalPersonType { get; set; }
    public IList<LegalPersonReviewActLic>? TheCLPLegalPersonReviewActLicList { get; set; }
    public IList<LegalPersonReviewAttach>? TheCLPLegalPersonReviewAttachList { get; set; }
    public IList<LegalPersonReviewClstrGrp>? TheCLPLegalPersonReviewClstrGrpList { get; set; }
    public IList<LegalPersonReviewPerson>? TheCLPLegalPersonReviewPrsnList { get; set; }
    public ParentNationalCode? TheParentNationalCode { get; set; }

    public ObjectStat? TheObjectStat { get; set; }
    public string? ReasonRequest { get; set; }
}

internal sealed class LegalPersonReviewType
{
    public string Code { get; set; } = "";
    public State State { get; set; }
    public string? Title { get; set; }
}

internal sealed class LegalPersonType
{
    public string Code { get; set; } = "";
    public State State { get; set; }
    public string? Title { get; set; }
}

internal sealed class ReferenceType
{
    public string Code { get; set; } = "";
    public string? Title { get; set; }
    public State State { get; set; }
}

internal sealed class LegalPersonReviewActLic
{
    public string DocFile { get; set; } = "";
    public FileExtension FileExtension { get; set; }
    public string? LastLicenseDateSH { get; set; }
    public string LicenseDateSH { get; set; } = "";
    public string LicenseNumber { get; set; } = "";
    public ReferenceType? TheCLPIReferenceType { get; set; }
}

internal sealed class AttachmentType
{
    public string Code { get; set; } = "";
    public State State { get; set; }
    public string? Title { get; set; }
}

internal sealed class LegalPersonReviewAttach
{
    public string AttachmentDocDate { get; set; } = "";
    public string AttachmentDocNo { get; set; } = "";
    public string? DocFile { get; set; }
    public FileExtension FileExtension { get; set; }
    public string? PageNum { get; set; }
    public AttachmentType? TheAttachmentType { get; set; }
    public string? Title { get; set; }
}

internal sealed class Cluster
{
    public string Code { get; set; } = "";
    public State State { get; set; }
    public string? Title { get; set; }
}

internal sealed class ClusterGroup
{
    public string Code { get; set; } = "";
    public State State { get; set; }
    public string? Title { get; set; }
}

internal sealed class LegalPersonReviewClstrGrp
{
    public Cluster? TheCLPICluster { get; set; }
    public ClusterGroup? TheCLPIClusterGroup { get; set; }
}

internal sealed class LegalPersonReviewField
{
    public string AppCode { get; set; } = "";
    public string UnitCode { get; set; } = "";
}

internal sealed class PostType
{
    public string Code { get; set; } = "";
    public State State { get; set; }
    public string? Title { get; set; }
}

internal sealed class LegalPersonReviewPersonPost
{
    public CSignStatus SignatureState { get; set; }
    public string? Description { get; set; }
    public string EndDate { get; set; } = "";
    public YesNo IsTopManager { get; set; }
    public string StartDate { get; set; } = "";
    public PostType? TheCLPIPostType { get; set; }
}

internal sealed class LegalPersonReviewPerson
{
    public string BirthDate { get; set; } = "";
    public string? DeathDate { get; set; }
    public string? DecreeDate { get; set; }
    public string? DecreeNo { get; set; }
    public string? DecreeValidityDate { get; set; }
    public string? FatherName { get; set; }
    public SexType Gender { get; set; }
    public YesNo LifeStatus { get; set; }
    public string? MobileNumber { get; set; }
    public string NationalityCode { get; set; } = "";
    public NationalityType NationalityType { get; set; }
    public string PersonFamily { get; set; } = "";
    public string PersonName { get; set; } = "";
    public PersonType PersonType { get; set; }
    public IList<LegalPersonReviewPersonPost>? TheCLPLegalPersonReviewPrsnPstList { get; set; }
}

internal sealed class NajaUnit
{
    public string Code { get; set; } = "";
    public State State { get; set; }
    public string? Title { get; set; }
}

internal sealed class ObjectStat
{
    public string Code { get; set; } = "";
    public State State { get; set; }
    public string? Title { get; set; }
}

internal sealed class ParentNationalCode
{
    public string NationalCode { get; set; } = "";
}
