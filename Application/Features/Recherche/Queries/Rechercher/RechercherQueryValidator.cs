using FluentValidation;

namespace Application.Features.Recherche.Queries.Rechercher;

public sealed class RechercherQueryValidator : AbstractValidator<RechercherQuery>
{
    public RechercherQueryValidator()
    {
        RuleFor(x => x.Terme)
            .NotEmpty()
            .MaximumLength(255);
    }
}
