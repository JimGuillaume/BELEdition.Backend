namespace Application.Common.Interfaces;

public interface INettoyeurHtml
{
    // Ne garde que la mise en forme de l'éditeur de scènes ; retire scripts, styles et attributs dangereux
    string Nettoyer(string html);
}
