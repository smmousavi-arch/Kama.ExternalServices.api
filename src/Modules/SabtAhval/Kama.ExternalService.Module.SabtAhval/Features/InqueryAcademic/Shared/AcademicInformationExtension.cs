namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryAcademic.Shared;

internal static class AcademicInformationExtension
{
    public static AcademicInformation ToAcademicInformation(this AcademicInformationResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        var domain = new AcademicInformation();

        if (response.Result?.Data == null || response.Result.Data.Count == 0)
        {
            return domain;
        }

        domain.Degrees = response.Result.Data
            .Select(MapDegree)
            .ToList();

        return domain;
    }

    private static Degree MapDegree(AcademicInformationDegree item)
    {
        if (item is null)
        {
            return new Degree();
        }

        AcademicInformationStudentUniInfo? uni = item.StudentUniInfo;
        AcademicInformationStudentInfo? info = item.StudentInfo;

        return new Degree
        {
            StudentStatusID = uni?.StudentStatusId ?? 0,
            StudentStatusDesc = uni?.StudentStatusDesc ?? "",
            StudyLevelID = uni?.StudyLevelId ?? 0,
            StudyLevelDesc = uni?.StudyLevelDesc ?? "",
            CourseStudyDesc = uni?.CourseStudyDesc ?? "",
            UniversityID = info?.UniversityId ?? 0,
            UniversityDesc = info?.UniversityDesc ?? "",
            UpdateDate = item.UpdateDate
        };
    }
}
