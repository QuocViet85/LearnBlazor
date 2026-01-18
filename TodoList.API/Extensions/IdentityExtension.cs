using System.Security.Claims;
using System.Security.Principal;

namespace TodoList.API.Extensions
{
    public static class IdentityExtension
    {
        public static string GetUserId(this ClaimsPrincipal user)
        {
            if (user.Identity.IsAuthenticated != true)
                return string.Empty;

            return user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
