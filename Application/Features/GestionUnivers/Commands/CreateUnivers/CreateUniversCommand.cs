using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.GestionUnivers.Commands.CreateUnivers;

public sealed record CreateUniversCommand(
    string Nom,
    string? DescriptionSuccincte,
    string? DescriptionDetaillee,
    IReadOnlyList<string>? IdsFiches) : IRequest<UniversDetailDto>;
