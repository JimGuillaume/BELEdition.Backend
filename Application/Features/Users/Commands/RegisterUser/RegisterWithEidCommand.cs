using Application.Common.Messaging;

namespace Application.Features.Users.Commands.RegisterUser;

// EidHash, Nom et Prenom viennent de la carte (InscriptionEidStore), jamais de la requête HTTP
public sealed record RegisterWithEidCommand(string EidHash, string Nom, string Prenom, string Email)
    : IRequest<RegisterWithEidResult>;

public enum RegisterWithEidStatus { Ok, EmailPris, CarteDejaLiee, Invalide }

// Token : l'utilisateur vient de prouver son identité avec sa carte, il est connecté directement
public sealed record RegisterWithEidResult(RegisterWithEidStatus Status, string? Token = null, string? Erreur = null);
