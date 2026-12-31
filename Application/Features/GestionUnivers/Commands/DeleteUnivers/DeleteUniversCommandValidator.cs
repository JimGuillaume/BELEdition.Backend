using FluentValidation;

namespace Application.Features.GestionUnivers.Commands.DeleteUnivers;

public sealed class DeleteUniversCommandValidator : AbstractValidator<DeleteUniversCommand>
{
    public DeleteUniversCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .Length(26);
    }
}
