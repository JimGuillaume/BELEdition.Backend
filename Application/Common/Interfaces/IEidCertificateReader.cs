using System.Security.Cryptography.X509Certificates;

namespace Application.Common.Interfaces;

public sealed record IdentiteEid(string NumeroNational, string Nom, string Prenom);

public interface IEidCertificateReader
{
    // null = absent, invalide, révoqué, ou pas le certificat d'authentification
    IdentiteEid? Lire(X509Certificate2? cert);
}