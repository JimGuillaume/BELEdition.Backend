using Application.Common.Interfaces;
using Application.Common.Messaging;

namespace Application.Features.Chapitres.Commands.DeleteChapitre;

public sealed class DeleteChapitreCommandHandler(IChapitreRepository chapitreRepository)
    : IRequestHandler<DeleteChapitreCommand, bool>
{
    public async Task<bool> Handle(DeleteChapitreCommand request, CancellationToken cancellationToken)
    {
        return await chapitreRepository.DeleteAsync(request.Id, DateTime.UtcNow, cancellationToken);
    }
}
