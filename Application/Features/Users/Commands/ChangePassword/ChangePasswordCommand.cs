using Application.Common.Messaging;

namespace Application.Features.Users.Commands.ChangePassword;

// UserId vient du claim « sub » du JWT, jamais du corps de la requête.
public sealed record ChangePasswordCommand(string UserId, string MotDePasseActuel, string NouveauMotDePasse)
    : IRequest<ChangePasswordResult>;
