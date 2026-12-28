using Application.Common.Messaging;

namespace Application.Features.Fiches.Commands.DeleteFiche;

// Soft delete (corbeille) ; retourne false si la fiche est absente ou déjà supprimée
public sealed record DeleteFicheCommand(string Id) : IRequest<bool>;
