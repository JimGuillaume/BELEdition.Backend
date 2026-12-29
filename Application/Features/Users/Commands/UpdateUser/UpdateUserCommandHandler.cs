using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Mappers;

namespace Application.Features.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandHandler(IUserRepository userRepository)
    : IRequestHandler<UpdateUserCommand, UpdateUserResult>
{
    public async Task<UpdateUserResult> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.Id, cancellationToken);
        if (user is null)
            return UpdateUserResult.Introuvable();

        // user.Email est déjà normalisé : garder sa propre adresse n'est pas un conflit
        var email = request.Email.Trim().ToLowerInvariant();
        if (email != user.Email && await userRepository.EmailExistsAsync(email, cancellationToken))
            return UpdateUserResult.EmailPris();

        var perdAcces = request.EstActif == false || request.EstSuspendu == true;
        if (perdAcces && await userRepository.EstDernierAdministrateurAsync(user.Id, cancellationToken))
            return UpdateUserResult.DernierAdministrateur();

        user.ModifierProfil(request.Nom, request.Prenom, request.Email, request.EstActif, request.EstSuspendu);

        await userRepository.UpdateAsync(user, cancellationToken);

        return UpdateUserResult.Ok(user.ToDto());
    }
}
