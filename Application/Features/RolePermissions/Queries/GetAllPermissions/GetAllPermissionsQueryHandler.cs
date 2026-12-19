using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.RolePermissions.Queries.GetAllPermissions;

public sealed class GetAllPermissionsQueryHandler(IRoleRepository roles)
    : IRequestHandler<GetAllPermissionsQuery, PermissionDto[]>
{
    public Task<PermissionDto[]> Handle(GetAllPermissionsQuery r, CancellationToken ct)
        => roles.GetAllPermissionsAsync(ct);
}
