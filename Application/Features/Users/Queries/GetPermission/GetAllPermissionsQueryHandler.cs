using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Users.Queries.GetPermission;

public sealed class GetAllPermissionsQueryHandler(IRoleRepository roles)
    : IRequestHandler<GetAllPermissionsQuery, PermissionDto[]>
{
    public Task<PermissionDto[]> Handle(GetAllPermissionsQuery r, CancellationToken ct)
        => roles.GetAllPermissionsAsync(ct);
}