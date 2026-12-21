using FluentValidation;

namespace Application.Features.Chapitres.Queries.GetChapitre;

public sealed class GetChapitreQueryValidator : AbstractValidator<GetChapitreQuery>
{
    public GetChapitreQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .Length(26);
    }
}
