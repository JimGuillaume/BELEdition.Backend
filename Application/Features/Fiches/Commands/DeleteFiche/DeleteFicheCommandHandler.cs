using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;

namespace Application.Features.Fiches.Commands.DeleteFiche;

public sealed class DeleteFicheCommandHandler(IFicheRepository ficheRepository, ControleAcces controleAcces)
    : IRequestHandler<DeleteFicheCommand, bool>
{
    public async Task<bool> Handle(DeleteFicheCommand request, CancellationToken cancellationToken)
    {
        var fiche = await ficheRepository.GetByIdAsync(request.Id, cancellationToken);
        if (fiche is null)
        {
            return false;
        }

        controleAcces.VerifierGestion(fiche.IdAuteur);

        return await ficheRepository.DeleteAsync(request.Id, DateTime.UtcNow, cancellationToken);
    }
}
