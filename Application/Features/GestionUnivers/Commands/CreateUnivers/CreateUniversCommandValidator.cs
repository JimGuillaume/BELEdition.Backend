using Application.Common.Validation;
using FluentValidation;

namespace Application.Features.GestionUnivers.Commands.CreateUnivers;

public sealed class CreateUniversCommandValidator : AbstractValidator<CreateUniversCommand>
{
    public CreateUniversCommandValidator()
    {
        RuleFor(x => x.Nom)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.DescriptionSuccincte)
            .MaximumLength(500);

        RuleFor(x => x.IdsFiches)
            .Must(ids => ids!.Count <= ReglesEncyclopedie.MaxLiaisons)
            .WithMessage($"{ReglesEncyclopedie.MaxLiaisons} liaisons au maximum.")
            .When(x => x.IdsFiches is not null);

        RuleForEach(x => x.IdsFiches)
            .NotEmpty()
            .Length(26);
    }
}
