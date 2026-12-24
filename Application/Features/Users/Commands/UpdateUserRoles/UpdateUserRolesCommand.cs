using Application.Common.Messaging;

namespace Application.Features.Users.Commands.UpdateUserRoles;

// ActeurId vient du claim « sub » du JWT (l'admin qui fait la modification), jamais du corps.
public sealed record UpdateUserRolesCommand(string ActeurId, string UserId, string[] Roles)
    : IRequest<UpdateUserRolesResult>;