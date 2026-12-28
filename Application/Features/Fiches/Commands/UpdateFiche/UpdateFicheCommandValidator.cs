using Application.Common.Validation;
using FluentValidation;

namespace Application.Features.Fiches.Commands.UpdateFiche;

public sealed class UpdateFicheCommandValidator : AbstractValidator<UpdateFicheCommand>
{
    public UpdateFicheCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .Length(26);

        RuleFor(x => x.Nom)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.DescriptionSuccincte)
            .MaximumLength(500);

        RuleFor(x => x.Usage).MaximumLength(1000);
        RuleFor(x => x.MoyenAcces).MaximumLength(1000);
        RuleFor(x => x.Temporalite).MaximumLength(1000);
        RuleFor(x => x.Cause).MaximumLength(1000);
        RuleFor(x => x.Effets).MaximumLength(1000);

        RuleFor(x => x.IdsUnivers)
            .Must(ids => ids!.Count <= ReglesEncyclopedie.MaxLiaisons)
            .WithMessage($"{ReglesEncyclopedie.MaxLiaisons} liaisons au maximum.")
            .When(x => x.IdsUnivers is not null);

        RuleForEach(x => x.IdsUnivers)
            .NotEmpty()
            .Length(26);
    }
}
