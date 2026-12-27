using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Oeuvres.Queries.GetAllOeuvres;

// Toutes les oeuvres avec OEUVRE_LIRE_TOUTES, sinon seulement celles de l'utilisateur connecté
public sealed record GetAllOeuvresQuery : IRequest<IReadOnlyList<OeuvreDto>>;
