namespace Kama.ExternalService.Module.BonyadShahid.Features.Inquiry.Shared;

internal sealed class BonyadShahidInquiryResult
{
    public string ApplicantId { get; set; } = "";

    // ASR — prisoner of war (اسیر)
    public bool IsAsr { get; set; }
    public bool IsAsrChild { get; set; }
    public bool IsAsrParent { get; set; }
    public bool IsAsrSibling { get; set; }
    public bool IsAsrSpouse { get; set; }
    public List<int> CaptivityDurationDays { get; set; } = [];
    public List<int> ParentCaptivityDurationDays { get; set; } = [];
    public List<int> SpouseCaptivityDurationDays { get; set; } = [];

    // AZD — liberated prisoner of war (آزاده)
    public bool IsAzd { get; set; }
    public bool IsAzdChild { get; set; }
    public bool IsAzdSpouse { get; set; }

    // JBZ — war-injured veteran (جانباز)
    public bool IsJbz { get; set; }
    public bool IsJbzChild { get; set; }
    public bool IsJbzSpouse { get; set; }
    public byte JbzPercent { get; set; }
    public byte ParentJbzPercent { get; set; }
    public byte SpouseJbzPercent { get; set; }

    // MFQ — missing in action (مفقود)
    public bool IsMfq { get; set; }
    public bool IsMfqChild { get; set; }
    public bool IsMfqParent { get; set; }
    public bool IsMfqSibling { get; set; }
    public bool IsMfqSpouse { get; set; }

    // SHD — martyr (شهید)
    public bool IsShd { get; set; }
    public bool IsShdChild { get; set; }
    public bool IsShdParent { get; set; }
    public bool IsShdRelated { get; set; }
    public bool IsShdSibling { get; set; }
    public bool IsShdSpouse { get; set; }
}
