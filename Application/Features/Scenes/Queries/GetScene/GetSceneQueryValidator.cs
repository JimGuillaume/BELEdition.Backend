using FluentValidation;

namespace Application.Features.Scenes.Queries.GetScene;

public sealed class GetSceneQueryValidator : AbstractValidator<GetSceneQuery>
{
    public GetSceneQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .Length(26);
    }
}
