using Application.Common.Interfaces;
using Application.Common.Messaging;

namespace Application.Features.Users.Queries.GetUserRoles;

public sealed class GetUserRolesQueryHandler(IUserRepository users)
    : IRequestHandler<GetUserRolesQuery, string[]?>
{
    public async Task<string[]?> Handle(GetUserRolesQuery request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(request.UserId, ct);
        if (user is null) return null;

        return await users.GetRolesAsync(user.Id, ct);
    }
}