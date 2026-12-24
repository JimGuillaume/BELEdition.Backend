using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;

namespace Application.Features.Chapitres.Commands.DeleteChapitre;

public sealed class DeleteChapitreCommandHandler(IChapitreRepository chapitreRepository, ControleAcces controleAcces)
    : IRequestHandler<DeleteChapitreCommand, bool>
{
    public async Task<bool> Handle(DeleteChapitreCommand request, CancellationToken cancellationToken)
    {
        var chapitre = await chapitreRepository.GetByIdAsync(request.Id, cancellationToken);
        if (chapitre is null)
        {
            return false;
        }

        controleAcces.VerifierGestion(chapitre.IdAuteur);

        return await chapitreRepository.DeleteAsync(request.Id, DateTime.UtcNow, cancellationToken);
    }
}
