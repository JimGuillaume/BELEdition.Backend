using Application.Common.Interfaces;
using Application.Common.Messaging;

namespace Application.Features.Users.Queries.GetRoles;

public sealed class GetAllRolesQueryHandler(IUserRepository users)
    : IRequestHandler<GetAllRolesQuery, string[]>
{
    public Task<string[]> Handle(GetAllRolesQuery request, CancellationToken ct)
        => users.GetAllRolesAsync(ct);
}