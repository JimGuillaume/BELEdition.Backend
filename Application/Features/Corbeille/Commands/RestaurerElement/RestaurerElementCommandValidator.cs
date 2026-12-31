using Application.Common.Security;
using FluentValidation;

namespace Application.Features.Corbeille.Commands.RestaurerElement;

public sealed class RestaurerElementCommandValidator : AbstractValidator<RestaurerElementCommand>
{
    public RestaurerElementCommandValidator()
    {
        RuleFor(x => x.Type)
            .Must(type => TypesCorbeille.Tous.Contains(type))
            .WithMessage($"Le type doit être l'un des suivants : {string.Join(", ", TypesCorbeille.Tous)}.");

        RuleFor(x => x.Id)
            .NotEmpty()
            .Length(26);
    }
}
