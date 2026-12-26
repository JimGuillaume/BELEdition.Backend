using System.Security.Cryptography;
using Microsoft.Extensions.Caching.Memory;

namespace Api.Common;

// Le JWT ne passe jamais dans l'URL : on redirige avec un code à usage unique (60 s).
public sealed class CodeEchangeStore(IMemoryCache cache)
{
    public string Creer(string jwt)
    {
        var code = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
        cache.Set("echange:" + code, jwt, TimeSpan.FromSeconds(60));
        return code;
    }

    public string? Consommer(string code)
    {
        var cle = "echange:" + code;
        if (!cache.TryGetValue(cle, out string? jwt)) return null;
        cache.Remove(cle);
        return jwt;
    }
}