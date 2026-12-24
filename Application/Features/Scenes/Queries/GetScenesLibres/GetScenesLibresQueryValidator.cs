using FluentValidation;

namespace Application.Features.Scenes.Queries.GetScenesLibres;

public sealed class GetScenesLibresQueryValidator : AbstractValidator<GetScenesLibresQuery>
{
    public GetScenesLibresQueryValidator()
    {
        RuleFor(x => x.IdAuteur)
            .NotEmpty()
            .Length(26);
    }
}
