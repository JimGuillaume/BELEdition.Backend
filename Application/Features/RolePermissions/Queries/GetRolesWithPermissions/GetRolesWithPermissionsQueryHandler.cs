using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.RolePermissions.Queries.GetRolesWithPermissions;

public sealed class GetRolesWithPermissionsQueryHandler(IRoleRepository roles)
    : IRequestHandler<GetRolesWithPermissionsQuery, RoleDto[]>
{
    public Task<RoleDto[]> Handle(GetRolesWithPermissionsQuery r, CancellationToken ct)
        => roles.GetRolesWithPermissionsAsync(ct);
}
