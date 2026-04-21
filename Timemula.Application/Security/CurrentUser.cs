using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Timemula.Domain.Abstracts;

namespace Timemula.Application.Security;

public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public long? GetUserId() {
        var idString =
               httpContextAccessor.HttpContext?
               .User?
               .FindFirst(ClaimTypes.UserData)
               ?.Value;

        if (long.TryParse(idString, out var id))
            return id;

        return null;
    }

    public long? CompanyId()
    {
        var idString =
            httpContextAccessor.HttpContext?
                .User?
                .FindFirst("CompanyId")
                ?.Value;

        if (long.TryParse(idString, out var id))
            return id;

        return null;
    }
}
