using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;

namespace Application.Features.Users.Commands.UpdateUserRoles;

public sealed class UpdateUserRolesCommandHandler(IUserRepository users)
    : IRequestHandler<UpdateUserRolesCommand, UpdateUserRolesResult>
{
    public async Task<UpdateUserRolesResult> Handle(UpdateUserRolesCommand request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(request.UserId, ct);
        if (user is null || user.DateSuppression is not null)
            return UpdateUserRolesResult.Introuvable();

        var roles = (request.Roles ?? [])
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim())
            .Distinct()
            .ToArray();

        if (roles.Length == 0)
            return UpdateUserRolesResult.Invalide("Au moins un rôle est requis.");

        // Vérifié ici pour renvoyer un 400 propre ; SetRolesAsync lève une exception en dernier recours.
        var existants = await users.GetAllRolesAsync(ct);
        var inconnus = roles.Except(existants).ToArray();
        if (inconnus.Length > 0)
            return UpdateUserRolesResult.Invalide("Rôle inconnu : " + string.Join(", ", inconnus));

        // Un admin ne peut pas se retirer lui-même le rôle Administrateur (évite de se bloquer).
        if (request.ActeurId == user.Id && !roles.Contains(Roles.Administrateur))
            return UpdateUserRolesResult.Invalide("Vous ne pouvez pas retirer votre propre rôle Administrateur.");

        // Les permissions sont dans le JWT : nouveau stamp → les anciens tokens de cet utilisateur sont révoqués.
        user.RenouvelerSecurityStamp();
        await users.SetRolesAsync(user, roles, ct);

        return UpdateUserRolesResult.Ok(roles);
    }
}