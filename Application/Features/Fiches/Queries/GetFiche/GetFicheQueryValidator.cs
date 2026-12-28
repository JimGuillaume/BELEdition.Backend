using FluentValidation;

namespace Application.Features.Fiches.Queries.GetFiche;

public sealed class GetFicheQueryValidator : AbstractValidator<GetFicheQuery>
{
    public GetFicheQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .Length(26);
    }
}
