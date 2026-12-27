using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;

namespace Application.Features.Oeuvres.Commands.DeleteOeuvre;

public sealed class DeleteOeuvreCommandHandler(IOeuvreRepository oeuvreRepository, ControleAcces controleAcces)
    : IRequestHandler<DeleteOeuvreCommand, bool>
{
    public async Task<bool> Handle(DeleteOeuvreCommand request, CancellationToken cancellationToken)
    {
        var oeuvre = await oeuvreRepository.GetByIdAsync(request.Id, cancellationToken);
        if (oeuvre is null)
        {
            return false;
        }

        controleAcces.VerifierGestion(oeuvre.IdAuteur);

        return await oeuvreRepository.DeleteAsync(request.Id, DateTime.UtcNow, cancellationToken);
    }
}
