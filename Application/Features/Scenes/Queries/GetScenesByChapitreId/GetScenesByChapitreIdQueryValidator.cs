using FluentValidation;

namespace Application.Features.Scenes.Queries.GetScenesByChapitreId;

public sealed class GetScenesByChapitreIdQueryValidator : AbstractValidator<GetScenesByChapitreIdQuery>
{
    public GetScenesByChapitreIdQueryValidator()
    {
        RuleFor(x => x.ChapitreId)
            .NotEmpty()
            .Length(26);
    }
}
