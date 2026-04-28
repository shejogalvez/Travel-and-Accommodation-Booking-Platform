// Sotlen from https://stackoverflow.com/questions/30701006/how-to-get-the-current-logged-in-user-id-in-asp-net-core
using System.Security.Claims;

namespace Backend.Auth.Utils;

public static class ClaimsPrincipalExtensions
{
    public static int GetLoggedInUserId(this ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);

        var loggedInUserId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        return loggedInUserId is not null ? (int)Convert.ChangeType(loggedInUserId, typeof(int)) : 0;
    }
}
