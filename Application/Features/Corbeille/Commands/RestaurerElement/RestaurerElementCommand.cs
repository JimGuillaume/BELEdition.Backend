using Application.Common.Messaging;

namespace Application.Features.Corbeille.Commands.RestaurerElement;

public sealed record RestaurerElementCommand(string Type, string Id) : IRequest<RestaurerElementResult>;
