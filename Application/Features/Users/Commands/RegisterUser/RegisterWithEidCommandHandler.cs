using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Domain.Entities;

namespace Application.Features.Users.Commands.RegisterUser;

public sealed class RegisterWithEidCommandHandler(IUserRepository users, IJwtTokenGenerator jwt)
    : IRequestHandler<RegisterWithEidCommand, RegisterWithEidResult>
{
    public async Task<RegisterWithEidResult> Handle(RegisterWithEidCommand r, CancellationToken ct)
    {
        if (await users.GetByEidHashAsync(r.EidHash, ct) is not null)
            return new(RegisterWithEidStatus.CarteDejaLiee,
                Erreur: "Un compte est déjà lié à cette carte e-ID. Connectez-vous avec votre carte.");

        // Ne jamais lier la carte au compte existant : connaître une adresse e-mail suffirait à le voler
        if (await users.EmailExistsAsync(r.Email.Trim().ToLowerInvariant(), ct))
            return new(RegisterWithEidStatus.EmailPris,
                Erreur: "Un compte existe déjà avec cette adresse e-mail.");

        User user;
        try { user = User.CreerAvecItsme(r.Nom, r.Prenom, r.Email, r.EidHash); }
        catch (ArgumentException ex) { return new(RegisterWithEidStatus.Invalide, Erreur: ex.Message); }

        await users.AddAsync(user, [Roles.Auteur], ct);
        return new(RegisterWithEidStatus.Ok, jwt.Generate(user));
    }
}
