using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;

namespace Application.Features.Corbeille.Commands.RestaurerElement;

public sealed class RestaurerElementCommandHandler(
    ICorbeilleRepository corbeilleRepository, ControleAcces controleAcces)
    : IRequestHandler<RestaurerElementCommand, RestaurerElementResult>
{
    public async Task<RestaurerElementResult> Handle(
        RestaurerElementCommand request, CancellationToken cancellationToken)
    {
        controleAcces.VerifierRestauration(request.Type);

        // Restauré sous un parent supprimé, l'élément resterait inaccessible
        var parent = await corbeilleRepository.GetParentSupprimeAsync(request.Type, request.Id, cancellationToken);
        if (parent is not null)
        {
            return RestaurerElementResult.ParentSupprime(parent);
        }

        return await corbeilleRepository.RestaurerAsync(request.Type, request.Id, cancellationToken)
            ? RestaurerElementResult.Ok()
            : RestaurerElementResult.Introuvable();
    }
}
