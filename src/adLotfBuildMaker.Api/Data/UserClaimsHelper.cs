using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;

namespace adLotfBuildMaker.Api.Data;

public static class UserClaimsHelper
{
    public static bool CheckIsWikiAccessGranted(this ClaimsPrincipal user)
    {
        if (!CheckIsUserLoginValid(user))
        {
            return false;
        }
        
        bool isWikiRoleOk =  IsUserHasRealmRole(user, "adlotf_wiki_role_r");
        return isWikiRoleOk;
    }

    public static bool CheckIsBuildsAccessGranted(this ClaimsPrincipal user)
    {
        if (!CheckIsUserLoginValid(user))
        {
            return false;
        }

        bool isBuildsRoleOk = IsUserHasRealmRole(user, "adlotf_builds_role_r");
        return isBuildsRoleOk;
    }

    private static bool IsUserHasRealmRole(
          ClaimsPrincipal user
        , string nameOfRole
    )
    {
        var realmAccessClaim = user?.Claims?.Where(c => c.Type == "realm_access")?.FirstOrDefault();
        if (realmAccessClaim is null)
        {
            return false;
        }
        
        var claimJsonDataRaw = realmAccessClaim.Value;
        var claimJsonData = JsonDocument.Parse(claimJsonDataRaw);
        if (claimJsonData is null)
        {
            return false;
        }

        var realmRoles = claimJsonData.RootElement.GetProperty("roles").EnumerateArray();
        
        bool result =  realmRoles.Any(r => r.GetString() == nameOfRole);
        return result;
    }

    private static bool CheckIsUserLoginValid(this ClaimsPrincipal user)
    {
        if (user is null)
        {
            return false;
        }

        var userEmail = user?.FindFirstValue(JwtRegisteredClaimNames.Email);
        bool isEmailBad = string.IsNullOrEmpty(userEmail);
        bool isEmailOk = !isEmailBad;

        return isEmailOk;
    }
}