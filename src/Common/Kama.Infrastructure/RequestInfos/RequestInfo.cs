using System.Security.Claims;
using Kama.Application;
using Kama.Application.RequestInfos;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace Kama.Infrastructure.RequestInfos;

public class RequestInfo(
    IHttpContextAccessor httpContextAccessor,
    ITokenService jwtTokenService) : IRequestInfo
{
    public string Authorization
    {
        get
        {
            string result = GetValueFromToken<string>(Claims.Authorization);
            result ??= GetValueFromHeader<string>(Claims.Authorization);
            return result;
        }
    }

    public string Token
    {
        get
        {
            string result = GetValueFromToken<string>(Claims.Token);
            result ??= GetValueFromHeader<string>(Claims.Token);
            return result;
        }
    }

    public string SsoToken
    {
        get
        {
            string result = GetValueFromToken<string>(Claims.SsoToken);
            result ??= GetValueFromHeader<string>(Claims.SsoToken);
            return result;
        }
    }

    public string Password
    {
        get
        {
            string result = GetValueFromToken<string>(Claims.Password);
            result ??= GetValueFromHeader<string>(Claims.Password);
            return result;
        }
    }

    public int? WorkUnitId
    {
        get
        {
            int? result = GetValueFromToken<int?>(Claims.WorkUnitId);
            result ??= GetValueFromHeader<int?>(Claims.WorkUnitId);
            return result;
        }
    }

    public byte? WorkunitType
    {
        get
        {
            byte? result = GetValueFromToken<byte?>(Claims.WorkunitType);
            result ??= GetValueFromHeader<byte?>(Claims.WorkunitType);
            return result;
        }
    }

    public byte? WorkunitSubType
    {
        get
        {
            byte? result = GetValueFromToken<byte?>(Claims.WorkunitSubType);
            result ??= GetValueFromHeader<byte?>(Claims.WorkunitSubType);
            return result;
        }
    }


    public string RemoteIP
    {
        get
        {
            string result = GetValueFromToken<string>("RemoteIP");
            result ??= GetValueFromHeader<string>("RemoteIP");
            return result;
        }
    }

    public string AppURL
    {
        get
        {
            string result = GetValueFromToken<string>(Claims.AppURL);
            result ??= GetValueFromHeader<string>(Claims.AppURL);
            return result;
        }
    }

    public Guid? ApplicationId
    {
        get
        {
            Guid? result = GetValueFromToken<Guid?>(Claims.ApplicationId);
            result ??= GetValueFromHeader<Guid?>(Claims.ApplicationId);
            return result;
        }
    }

    public Guid? ClientId
    {
        get
        {
            Guid? result = GetValueFromToken<Guid?>(Claims.ClientId);
            result ??= GetValueFromHeader<Guid?>(Claims.ClientId);
            return result;
        }
    }

    public Guid? DepartmentId
    {
        get
        {
            Guid? result = GetValueFromToken<Guid?>(Claims.DepartmentId);
            result ??= GetValueFromHeader<Guid?>(Claims.DepartmentId);
            return result;
        }
    }

    public byte? DepartmentType
    {
        get
        {
            byte? result = GetValueFromToken<byte?>(Claims.DepartmentType);
            result ??= GetValueFromHeader<byte?>(Claims.DepartmentType);
            return result;
        }
    }

    public int? ProvinceId
    {
        get
        {
            int? result = GetValueFromToken<int?>(Claims.ProvinceId);
            result ??= GetValueFromHeader<int?>(Claims.ProvinceId);
            return result;
        }
    }

    public Guid? PositionId
    {
        get
        {
            Guid? result = GetValueFromToken<Guid?>(Claims.PositionId);
            result ??= GetValueFromHeader<Guid?>(Claims.PositionId);
            return result;
        }
    }

    public byte? PositionType
    {
        get
        {
            byte? result = GetValueFromToken<byte?>(Claims.PositionType);
            result ??= GetValueFromHeader<byte?>(Claims.PositionType);
            return result;
        }
    }

    public byte? PositionSubType
    {
        get
        {
            byte? result = GetValueFromToken<byte?>(Claims.PositionSubType);
            result ??= GetValueFromHeader<byte?>(Claims.PositionSubType);
            return result;
        }
    }

    public int? UserId
    {
        get
        {
            int? result = GetValueFromToken<int?>(Claims.UserId);
            result ??= GetValueFromHeader<int?>(Claims.UserId);
            return result;
        }
    }
    public int? RoleId
    {
        get
        {
            int? result = GetValueFromToken<int?>(Claims.RoleId);
            result ??= GetValueFromHeader<int?>(Claims.RoleId);
            return result;
        }
    }

    public byte? UserType
    {
        get
        {
            byte? result = GetValueFromToken<byte?>(Claims.UserType);
            result ??= GetValueFromHeader<byte?>(Claims.UserType);
            return result;
        }
    }

    public string UserName
    {
        get
        {
            string result = GetValueFromToken<string>(Claims.UserName);
            result ??= GetValueFromHeader<string>(Claims.UserName);
            return result;
        }
    }

    public string SsoKey
    {
        get
        {
            string result = GetValueFromToken<string>(Claims.SsoKey);
            result ??= GetValueFromHeader<string>(Claims.SsoKey);
            return result;
        }
    }

    public Guid? Sub
    {
        get
        {
            Guid? result = GetValueFromToken<Guid?>("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
            result ??= GetValueFromHeader<Guid?>("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
            return result;
        }
    }

    public string NationalCode
    {
        get
        {
            string result = GetValueFromToken<string>(Claims.NationalCode);
            result ??= GetValueFromHeader<string>(Claims.NationalCode);
            return result;
        }
    }

    public string UserAgent
    {
        get
        {
            string result = GetValueFromToken<string>(Claims.UserAgent);
            result ??= GetValueFromHeader<string>(Claims.UserAgent);
            return result;
        }
    }

    public string SsoTicket
    {
        get
        {
            string result = GetValueFromToken<string>(Claims.SsoTicket);
            result ??= GetValueFromHeader<string>(Claims.SsoTicket);
            return result;
        }
    }


    public Guid? MasterPasswordID
    {
        get
        {
            Guid? result = GetValueFromToken<Guid?>(Claims.MasterPasswordID);
            result ??= GetValueFromHeader<Guid?>(Claims.MasterPasswordID);
            return result;
        }
    }

    public string PermissionKey
    {
        get
        {
            string result = GetValueFromToken<string>(Claims.PermissionKey);
            result ??= GetValueFromHeader<string>(Claims.PermissionKey);
            return result;
        }
    }

    public T GetValueFromToken<T>(string key)
    {
        string? token = httpContextAccessor.HttpContext?.Request?.Headers.Authorization.ToString().Replace("Bearer ", string.Empty).Replace("bearer ", string.Empty);
        if (string.IsNullOrWhiteSpace(token))
        {
            return default;
        }

        if (cacheUserClaims.Count == 0)
        {
            cacheUserClaims = jwtTokenService.ValidateTokenAsync(token).Result.Claims.ToList();
        }

        return CastValue<T>(value: cacheUserClaims.Find(claim => claim.Type == key)?.Value!);
    }


    private List<Claim> cacheUserClaims = [];

    public T GetValueFromHeader<T>(string key) => CastValue<T>(httpContextAccessor.HttpContext?.Request?.Headers[key]!);

    private T CastValue<T>(string value)
    {
        if (value is T variable)
        {
            return variable;
        }

        try
        {
            if (value != null && !string.IsNullOrEmpty(value))
            {
                string item = JsonConvert.SerializeObject(value);
                return JsonConvert.DeserializeObject<T>(item);
            }

            return JsonConvert.DeserializeObject<T>(string.Empty);
        }
        catch
        {
            return default;
        }
    }

}
