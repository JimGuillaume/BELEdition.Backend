using Application.Common.Interfaces;
using Application.Common.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Api.Common;

public static class SecurityStampValidation
{
    public static async Task OnTokenValidated(TokenValidatedContext context)
    {
        var id = context.Principal?.FindFirst("sub")?.Value;
        var stamp = context.Principal?.FindFirst(SecurityStampClaim.Type)?.Value;

        // JWT émis avant l'ajout du claim : refusé, l'utilisateur doit se reconnecter.
        if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(stamp))
        {
            context.Fail("Jeton invalide.");
            return;
        }

        var users = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
        var user = await users.GetByIdAsync(id, context.HttpContext.RequestAborted);

        if (user is null || user.EstSupprime || !user.EstActif || user.EstSuspendu
            || !string.Equals(user.SecurityStamp, stamp, StringComparison.Ordinal))
        {
            context.Fail("Jeton révoqué.");
        }
    }
}
