using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Chapitres.Commands.CreateChapitre;

public sealed record CreateChapitreCommand(
    string? IdOeuvre,
    string IdAuteur,
    string IdStatut,
    string Titre,
    string? Resume,
    string? Contenu,
    int Ordre) : IRequest<ChapitreDto>;
