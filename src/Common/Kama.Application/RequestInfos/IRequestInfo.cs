namespace Kama.Application.RequestInfos;
public interface IRequestInfo
{
    string Authorization { get; }
    string Token { get; }
    int? UserId { get; }
    Guid? Sub { get; }
    int? RoleId { get; }
    string UserName { get; }
    string Password { get; }
    Guid? ApplicationId { get; }
    Guid? ClientId { get; }
    Guid? DepartmentId { get; }
    Guid? PositionId { get; }
    int? ProvinceId { get; }
    string RemoteIP { get; }
    string AppURL { get; }
    string SsoKey { get; }
    string SsoToken { get; }
    string NationalCode { get; }
    string UserAgent { get; }
    Guid? MasterPasswordID { get; }
    byte? PositionType { get; }
    string PermissionKey { get; }
    byte? PositionSubType { get; }
    byte? UserType { get; }
    int? WorkUnitId { get; }
    byte? WorkunitType { get; }
    byte? WorkunitSubType { get; }
    string SsoTicket { get; }
    byte? DepartmentType { get; }

}
