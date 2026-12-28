using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Common.Validation;
using Application.Mappers;
using Application.Models;
using Domain.Entities;

namespace Application.Features.GestionUnivers.Commands.CreateUnivers;

public sealed class CreateUniversCommandHandler(
    IUniversRepository universRepository,
    IFicheRepository ficheRepository,
    ControleAcces controleAcces)
    : IRequestHandler<CreateUniversCommand, UniversDetailDto>
{
    public async Task<UniversDetailDto> Handle(CreateUniversCommand request, CancellationToken cancellationToken)
    {
        // L'auteur est l'utilisateur connecté, jamais une valeur envoyée par le client
        var idAuteur = controleAcces.IdUtilisateur;
        controleAcces.VerifierGestion(idAuteur);

        var idsFiches = (request.IdsFiches ?? []).Distinct().ToList();
        await ficheRepository.ExigerFichesDeAsync(idsFiches, idAuteur, cancellationToken);

        var univers = new Univers
        {
            IdAuteur = idAuteur,
            Nom = request.Nom,
            DescriptionSuccincte = request.DescriptionSuccincte,
            DescriptionDetaillee = request.DescriptionDetaillee,
            DateCreation = DateTime.UtcNow,
        };

        await universRepository.AddAsync(univers, idsFiches, cancellationToken);

        return univers.ToDetailDto(await ficheRepository.GetByUniversIdAsync(univers.Id, cancellationToken));
    }
}
