namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryAcademic.Shared;

internal sealed class AcademicInformationResponse
{
    public AcademicInformationResult Result { get; set; } = new();
    public AcademicInformationStatus Status { get; set; } = new();
}

internal sealed class AcademicInformationResult
{
    public List<AcademicInformationDegree> Data { get; set; } = new();
    public AcademicInformationStatus Status { get; set; } = new();
}

internal sealed class AcademicInformationDegree
{
    public AcademicInformationPersonInfo PersonInfo { get; set; } = new();
    public AcademicInformationStudentUniInfo StudentUniInfo { get; set; } = new();
    public AcademicInformationStudentMsrtInfo StudentMsrtInfo { get; set; } = new();
    public AcademicInformationStudentInfo StudentInfo { get; set; } = new();
    public DateTime? UpdateDate { get; set; }
}

internal sealed class AcademicInformationPersonInfo
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string IdentificationNo { get; set; } = "";
    public string IdentificationSerial { get; set; } = "";
    public string IdentificationIssuePlace { get; set; } = "";
    public string FatherName { get; set; } = "";
    public string BirthDate { get; set; } = "";
    public string BirthPlace { get; set; } = "";
    public string NationalCode { get; set; } = "";
    public string CitizenCode { get; set; } = "";
}

internal class AcademicInformationStudentUniInfo
{
    public int StudyLevelId { get; set; }
    public string StudyLevelDesc { get; set; } = "";
    public int StudyingModeId { get; set; }
    public string StudyingModeDesc { get; set; } = "";
    public int StudentStatusId { get; set; }
    public string StudentStatusDesc { get; set; } = "";
    public int CourseStudyId { get; set; }
    public string CourseStudyDesc { get; set; } = "";
    public string StartDateYear { get; set; } = "";
    public string StartDate { get; set; } = "";
    public string StopDate { get; set; } = "";
    public int EntranceTermId { get; set; }
    public string EntranceTermDesc { get; set; } = "";
    public int FacultyId { get; set; }
    public string FacultyDesc { get; set; } = "";
    public int GenderId { get; set; }
    public string GenderDesc { get; set; } = "";
    public int MilitaryStatusId { get; set; }
    public string MilitaryStatusDesc { get; set; } = "";
    public int MarriageStatusId { get; set; }
    public string MarriageStatusDesc { get; set; } = "";
    public int CountryId { get; set; }
    public string CountryDesc { get; set; } = "";
    public int ProvinceId { get; set; }
    public string ProvinceDesc { get; set; } = "";
}

internal sealed class AcademicInformationStudentMsrtInfo : AcademicInformationStudentUniInfo { }

internal sealed class AcademicInformationStudentInfo
{
    public string PersonCode { get; set; } = "";
    public int UniversityId { get; set; }
    public string UniversityDesc { get; set; } = "";
    public double TotalAverage { get; set; }
    public string EvaluationDate { get; set; } = "";
    public int InquirySource { get; set; }
    public string CertificateCode { get; set; } = "";
}

internal sealed class AcademicInformationStatus
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = "";
}
