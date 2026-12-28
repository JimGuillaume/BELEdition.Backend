using Application.Common.Validation;
using FluentValidation;

namespace Application.Features.GestionUnivers.Commands.UpdateUnivers;

public sealed class UpdateUniversCommandValidator : AbstractValidator<UpdateUniversCommand>
{
    public UpdateUniversCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .Length(26);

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
