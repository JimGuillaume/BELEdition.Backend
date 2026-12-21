using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Users.Queries.GetUser;

public sealed class GetAllUsersQueryHandler(IUserRepository userRepository)
    : IRequestHandler<GetAllUsersQuery, UserDto[]>
{
    public async Task<UserDto[]> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        var roles = await userRepository.GetRoleParUtilisateurAsync(cancellationToken);

        return users.Select(u => u.ToDto(roles.GetValueOrDefault(u.Id))).ToArray();
    }
}