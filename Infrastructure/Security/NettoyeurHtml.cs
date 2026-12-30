using Application.Common.Interfaces;
using Ganss.Xss;

namespace Infrastructure.Security;

public sealed class NettoyeurHtml : INettoyeurHtml
{
    // Balises et attributs produits par l'éditeur du frontend (Tiptap StarterKit)
    private readonly HtmlSanitizer _sanitizer = new(new HtmlSanitizerOptions
    {
        AllowedTags = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "p", "br", "hr", "h1", "h2", "h3", "h4", "h5", "h6",
            "strong", "b", "em", "i", "u", "s", "code", "pre",
            "blockquote", "ul", "ol", "li", "a",
        },
        AllowedAttributes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "href", "target", "rel", "title", "start", "type",
        },
        AllowedSchemes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "http", "https", "mailto", "tel" },
        UriAttributes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "href" },
    })
    {
        // Une balise inconnue est retirée mais son texte est conservé : on ne perd pas ce que l'auteur a écrit
        KeepChildNodes = true,
    };

    public string Nettoyer(string html) => _sanitizer.Sanitize(html);
}
