using Domain.Entities;
using FluentValidation;

namespace Application.Features.Fiches.Queries.GetMesFiches;

public sealed class GetMesFichesQueryValidator : AbstractValidator<GetMesFichesQuery>
{
    public GetMesFichesQueryValidator()
    {
        RuleFor(x => x.TypeFiche)
            .Must(type => TypesFiche.Tous.Contains(type))
            .WithMessage($"Type inconnu. Valeurs possibles : {string.Join(", ", TypesFiche.Tous)}.")
            .When(x => x.TypeFiche is not null);
    }
}
