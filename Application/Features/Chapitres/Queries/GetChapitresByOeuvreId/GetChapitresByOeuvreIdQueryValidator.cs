using FluentValidation;

namespace Application.Features.Chapitres.Queries.GetChapitresByOeuvreId;

public sealed class GetChapitresByOeuvreIdQueryValidator : AbstractValidator<GetChapitresByOeuvreIdQuery>
{
    public GetChapitresByOeuvreIdQueryValidator()
    {
        RuleFor(x => x.OeuvreId)
            .NotEmpty()
            .Length(26);
    }
}
