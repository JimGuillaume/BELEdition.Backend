using Application.Common.Messaging;

namespace Application.Features.Chapitres.Commands.DeleteChapitre;

// Soft delete (corbeille) ; retourne false si le chapitre est absent ou déjà supprimé
public sealed record DeleteChapitreCommand(string Id) : IRequest<bool>;
