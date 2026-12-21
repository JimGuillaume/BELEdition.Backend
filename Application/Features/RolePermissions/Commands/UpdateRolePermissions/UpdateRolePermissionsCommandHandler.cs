using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.RolePermissions.Commands.UpdateRolePermissions;

public sealed class UpdateRolePermissionsCommandHandler(IRoleRepository roles)
    : IRequestHandler<UpdateRolePermissionsCommand, UpdateRolePermissionsResult>
{
    // Sans elles, plus personne ne pourrait gérer les rôles ni les comptes.
    private static readonly string[] VerrouilleesAdmin = [Permissions.RoleGerer, Permissions.UtilisateurGerer];

    public async Task<UpdateRolePermissionsResult> Handle(UpdateRolePermissionsCommand r, CancellationToken ct)
    {
        var role = await roles.GetByIdAsync(r.RoleId, ct);
        if (role is null) return UpdateRolePermissionsResult.Introuvable();

        var codes = (r.Permissions ?? [])
            .Where(c => !string.IsNullOrWhiteSpace(c)).Select(c => c.Trim())
            .Distinct().Order().ToArray();

        // Permissions.All = codes qui ont une policy ; un code absent ne servirait à rien.
        var inconnues = codes.Except(Permissions.All).ToArray();
        if (inconnues.Length > 0)
            return UpdateRolePermissionsResult.Invalide("Permission inconnue : " + string.Join(", ", inconnues));

        if (role.Libelle == Roles.Administrateur)
        {
            var manquantes = VerrouilleesAdmin.Except(codes).ToArray();
            if (manquantes.Length > 0)
                return UpdateRolePermissionsResult.Invalide(
                    "Le rôle Administrateur doit garder : " + string.Join(", ", manquantes));
        }

        await roles.SetPermissionsAsync(role.Id, codes, ct);
        return UpdateRolePermissionsResult.Ok(role with { Permissions = codes });
    }
}
