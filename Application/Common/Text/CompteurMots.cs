using System.Net;
using System.Text.RegularExpressions;

namespace Application.Common.Text;

public static partial class CompteurMots
{
    // Compte les mots d'un texte HTML, balises et ponctuation isolée exclues
    public static int Compter(string html)
    {
        // Une balise en ligne ne coupe pas un mot (mo<b>t</b>), les autres oui (</p><p>)
        var texte = BaliseEnLigne().Replace(html, string.Empty);
        texte = WebUtility.HtmlDecode(Balise().Replace(texte, " "));

        return texte
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Count(mot => mot.Any(char.IsLetterOrDigit));
    }

    [GeneratedRegex(@"</?(?:a|b|code|em|i|mark|s|small|span|strong|sub|sup|u)(?:\s[^>]*)?>", RegexOptions.IgnoreCase)]
    private static partial Regex BaliseEnLigne();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex Balise();
}
