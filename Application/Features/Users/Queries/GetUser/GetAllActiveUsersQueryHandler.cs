using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Users.Queries.GetUser;

public sealed class GetAllActiveUsersQueryHandler(IUserRepository userRepository) : IRequestHandler<GetAllActiveUsersQuery, UserDto[]>
{
    public async Task<UserDto[]> Handle(GetAllActiveUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllActiveAsync(cancellationToken);
        var roles = await userRepository.GetRoleParUtilisateurAsync(cancellationToken);

        return users.Select(u => u.ToDto(roles.GetValueOrDefault(u.Id))).ToArray();
    }
}