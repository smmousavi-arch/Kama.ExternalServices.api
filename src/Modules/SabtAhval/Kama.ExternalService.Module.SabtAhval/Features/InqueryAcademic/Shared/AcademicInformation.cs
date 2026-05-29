namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryAcademic.Shared;

internal sealed class AcademicInformation
{
    public List<Degree> Degrees { get; set; }
}

internal sealed class Degree
{
    public int StudentStatusID { get; set; }
    public string StudentStatusDesc { get; set; }
    public int StudyLevelID { get; set; }
    public string StudyLevelDesc { get; set; }
    public string CourseStudyDesc { get; set; }
    public int UniversityID { get; set; }
    public string UniversityDesc { get; set; }
    public DateTime? UpdateDate { get; set; }
}
