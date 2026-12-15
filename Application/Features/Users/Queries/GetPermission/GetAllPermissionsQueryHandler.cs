using Application.Common.Interfaces;
using Application.Common.Messaging;
namespace Application.Features.Users.Queries.GetPermission;

public sealed class GetAllPermissionsQueryHandler(IUserRepository users)
    : IRequestHandler<GetAllPermissionsQuery, string[]>
{
    public Task<string[]> Handle(GetAllPermissionsQuery r, CancellationToken ct)
        => users.GetAllPermissionCodesAsync(ct);
}