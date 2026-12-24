using FluentValidation;

namespace Application.Features.Scenes.Commands.DeleteScene;

public sealed class DeleteSceneCommandValidator : AbstractValidator<DeleteSceneCommand>
{
    public DeleteSceneCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .Length(26);
    }
}
