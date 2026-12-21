using Application.Common.Messaging;

namespace Application.Features.Users.Queries.GetUserRoles;

// null = utilisateur introuvable (→ 404), tableau vide = aucun rôle.
public sealed record GetUserRolesQuery(string UserId) : IRequest<string[]?>;