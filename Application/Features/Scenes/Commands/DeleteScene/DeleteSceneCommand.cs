using Application.Common.Messaging;

namespace Application.Features.Scenes.Commands.DeleteScene;

// Soft delete (corbeille) ; retourne false si la scène est absente ou déjà supprimée
public sealed record DeleteSceneCommand(string Id) : IRequest<bool>;
