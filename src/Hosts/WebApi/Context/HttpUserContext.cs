using SharedKernel.Application.Abstractions;
using System.Security.Claims;

namespace WebApi.Context;

public class HttpUserContext(IHttpContextAccessor http) : IHttpUserContext
{
    public bool IsAuthenticated =>
        http.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

    public Guid UserId
    {
        get
        {
            var httpContext = http.HttpContext;

            if (httpContext?.User?.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException("Unauthorized.");

            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim?.Value is null || !Guid.TryParse(userIdClaim.Value, out var userId))
                throw new UnauthorizedAccessException("Invalid token.");

            return userId;
        }
    }
}
