using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;

namespace Application.Features.GestionUnivers.Commands.DeleteUnivers;

public sealed class DeleteUniversCommandHandler(IUniversRepository universRepository, ControleAcces controleAcces)
    : IRequestHandler<DeleteUniversCommand, bool>
{
    public async Task<bool> Handle(DeleteUniversCommand request, CancellationToken cancellationToken)
    {
        var univers = await universRepository.GetByIdAsync(request.Id, cancellationToken);
        if (univers is null)
        {
            return false;
        }

        controleAcces.VerifierGestion(univers.IdAuteur);

        return await universRepository.DeleteAsync(
            request.Id, DateTime.UtcNow, request.SupprimerFiches, cancellationToken);
    }
}
