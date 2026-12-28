using FluentValidation;

namespace Application.Features.GestionUnivers.Queries.GetUnivers;

public sealed class GetUniversQueryValidator : AbstractValidator<GetUniversQuery>
{
    public GetUniversQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .Length(26);
    }
}
