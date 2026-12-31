using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Fiches.Commands.CreateFiche;

public sealed record CreateFicheCommand(
    string TypeFiche,
    string Nom,
    string? DescriptionSuccincte,
    string? DescriptionDetaillee,
    string? Usage,
    string? MoyenAcces,
    string? Temporalite,
    string? Cause,
    string? Effets,
    IReadOnlyList<string>? IdsUnivers) : IRequest<FicheDetailDto>;
