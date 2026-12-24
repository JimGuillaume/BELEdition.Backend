using System.Security.Claims;
using Application.Common.Interfaces;

namespace Api.Common;

// Les claims "permission" sont ajoutés par SecurityStampValidation à chaque requête
public sealed class UtilisateurCourant(IHttpContextAccessor httpContextAccessor) : IUtilisateurCourant
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public string? Id => Principal?.FindFirstValue("sub");

    public bool APermission(string permission) => Principal?.HasClaim("permission", permission) ?? false;
}
