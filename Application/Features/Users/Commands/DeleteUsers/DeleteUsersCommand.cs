using Application.Common.Messaging;

namespace Application.Features.Users.Commands.DeleteUsers;

// ActeurId vient du claim « sub » du JWT, jamais du corps.
public sealed record DeleteUsersCommand(string ActeurId, string[] Ids) : IRequest<DeleteUsersResult>;