namespace Application.Features.Users.Commands.DeleteUsers;

// Ignores : introuvables, déjà supprimés, ou le compte de l'admin lui-même.
public sealed record DeleteUsersResult(string[] Supprimes, string[] Ignores);