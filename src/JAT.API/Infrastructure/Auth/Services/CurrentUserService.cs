using JAT.API.Common.Abstractions;
using Microsoft.Identity.Web;

namespace JAT.API.Infrastructure.Auth.Services
{
    public class CurrentUserService(
        IHttpContextAccessor httpContext) : ICurrentUserService
    {
        public Guid UserId
        {
            get
            {
                var user = httpContext.HttpContext?.User;
                var oid = user?.GetObjectId();

                return Guid.TryParse(oid, out var userId)
                    ? userId
                    : throw new UnauthorizedAccessException("User id claim is missing or invalid.");
            }
        }
    }
}
