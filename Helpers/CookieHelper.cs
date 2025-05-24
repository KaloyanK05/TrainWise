using System;
using System.Security.Claims;

public static class CookieHelper
{
    public static long GetUserIdFromClaimsPrincipal(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirst("UserId");

        if (userIdClaim != null && long.TryParse(userIdClaim.Value, out long userId))
        {
            return userId;
        }

        throw new Exception("User ID claim is missing or invalid.");
    }
}
