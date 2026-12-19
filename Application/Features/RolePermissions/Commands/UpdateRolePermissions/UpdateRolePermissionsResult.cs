using Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.RolePermissions.Commands.UpdateRolePermissions;

public enum UpdateRolePermissionsStatus { Ok, Introuvable, Invalide }

public sealed record UpdateRolePermissionsResult(
    UpdateRolePermissionsStatus Status, RoleDto? Role = null, string? Erreur = null)
{
    public static UpdateRolePermissionsResult Ok(RoleDto role) => new(UpdateRolePermissionsStatus.Ok, role);
    public static UpdateRolePermissionsResult Introuvable() => new(UpdateRolePermissionsStatus.Introuvable);
    public static UpdateRolePermissionsResult Invalide(string e) => new(UpdateRolePermissionsStatus.Invalide, Erreur: e);
}
