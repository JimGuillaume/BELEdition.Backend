using Application.Common.Messaging;

namespace Application.Features.GestionUnivers.Commands.DeleteUnivers;

// Soft delete (corbeille) ; retourne false si l'univers est absent ou déjà supprimé
// SupprimerFiches : supprime aussi ses fiches, sauf celles présentes dans un autre univers actif
public sealed record DeleteUniversCommand(string Id, bool SupprimerFiches) : IRequest<bool>;
