namespace Application.Features.Corbeille.Commands.RestaurerElement;

public enum RestaurerElementStatus { Ok, Introuvable, ParentSupprime }

public sealed record RestaurerElementResult(RestaurerElementStatus Status, string? Erreur = null)
{
    public static RestaurerElementResult Ok() => new(RestaurerElementStatus.Ok);
    public static RestaurerElementResult Introuvable() => new(RestaurerElementStatus.Introuvable);
    public static RestaurerElementResult ParentSupprime(string titre) =>
        new(RestaurerElementStatus.ParentSupprime, $"Restaurez d'abord « {titre} », qui est aussi dans la corbeille.");
}
