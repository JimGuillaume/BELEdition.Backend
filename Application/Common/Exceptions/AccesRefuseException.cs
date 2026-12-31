namespace Application.Common.Exceptions;

// Utilisateur connecté mais sans droit sur la ressource ; convertie en 403 par l'Api
public sealed class AccesRefuseException()
    : Exception("Vous n'avez pas accès à cette ressource.");
