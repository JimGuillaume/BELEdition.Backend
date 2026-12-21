using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Chapitres.Commands.UpdateChapitre;

// Retourne null si le chapitre est absent ou supprimé
// IdOeuvre null = chapitre détaché de son oeuvre
public sealed record UpdateChapitreCommand(
    string Id,
    string? IdOeuvre,
    string IdStatut,
    string Titre,
    string? Resume,
    string? Contenu,
    int Ordre) : IRequest<ChapitreDto?>;
