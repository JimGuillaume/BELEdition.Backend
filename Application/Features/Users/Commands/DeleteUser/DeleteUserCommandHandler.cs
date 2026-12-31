using Application.Common.Interfaces;
using Application.Common.Messaging;

namespace Application.Features.Users.Commands.DeleteUser;

public sealed class DeleteUserCommandHandler(IUserRepository userRepository)
    : IRequestHandler<DeleteUserCommand, DeleteUserResult>
{
    public async Task<DeleteUserResult> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.Id, cancellationToken);
        if (user is null)
            return DeleteUserResult.Introuvable();

        // Sinon plus personne ne pourrait gérer les comptes ni les rôles
        if (await userRepository.EstDernierAdministrateurAsync(user.Id, cancellationToken))
            return DeleteUserResult.DernierAdministrateur();

        user.Supprimer();

        await userRepository.UpdateAsync(user, cancellationToken);

        return DeleteUserResult.Ok();
    }
}
