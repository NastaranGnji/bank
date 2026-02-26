using System.Security.Claims;

namespace SimpleBank.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static long? GetUserId(this ClaimsPrincipal user)
        {
            return user?.FindFirst(ClaimTypes.NameIdentifier)?.Value is string id ? long.Parse(id) : (long?)null;
        }
    }
}
