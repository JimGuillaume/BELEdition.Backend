using System.Security.Cryptography.X509Certificates;
using Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Security;

public sealed class EidCertificateReader : IEidCertificateReader
{
    private readonly X509Certificate2Collection _racines = [];
    private readonly X509Certificate2Collection _intermediaires = [];
    private readonly bool _verifierRevocation;
    private readonly bool _modeDev;

    public EidCertificateReader(IConfiguration cfg)
    {
        _verifierRevocation = cfg.GetValue("Eid:VerifierRevocation", true);
        _modeDev = cfg.GetValue("Eid:ModeDev", false);

        var dossier = Path.Combine(AppContext.BaseDirectory, "Certificats", "Eid");
        foreach (var f in Directory.GetFiles(dossier, "*.crt"))
        {
            var c = X509CertificateLoader.LoadCertificateFromFile(f);
            (c.Subject == c.Issuer ? _racines : _intermediaires).Add(c);
        }
    }

    public IdentiteEid? Lire(X509Certificate2? cert)
    {
        if (cert is null) return null;
        if (!cert.GetNameInfo(X509NameType.SimpleName, false).EndsWith("(Authentication)")) return null;
        if (!_modeDev && !ChaineValide(cert)) return null;

        var nn = Champ(cert, "2.5.4.5");   // SERIALNUMBER = numéro national
        var nom = Champ(cert, "2.5.4.4");  // SN
        var prenom = Champ(cert, "2.5.4.42"); // G
        return nn is null || nom is null || prenom is null ? null : new IdentiteEid(nn, nom, prenom);
    }

    private bool ChaineValide(X509Certificate2 cert)
    {
        using var chaine = new X509Chain();
        var p = chaine.ChainPolicy;
        p.TrustMode = X509ChainTrustMode.CustomRootTrust;
        p.CustomTrustStore.AddRange(_racines);
        p.ExtraStore.AddRange(_intermediaires);
        p.RevocationMode = _verifierRevocation ? X509RevocationMode.Online : X509RevocationMode.NoCheck;
        p.RevocationFlag = X509RevocationFlag.EntireChain;
        return chaine.Build(cert);
    }

    private static string? Champ(X509Certificate2 cert, string oid) =>
        cert.SubjectName.EnumerateRelativeDistinguishedNames()
            .FirstOrDefault(r => r.GetSingleElementType().Value == oid)?.GetSingleElementValue();
}