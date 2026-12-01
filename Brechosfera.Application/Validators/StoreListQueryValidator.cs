using Brechosfera.Application.Requests.Queries;
using FluentValidation;

namespace Brechosfera.Application.Validators;

public sealed class StoreListQueryValidator : AbstractValidator<StoreListQuery>
{
    public StoreListQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("A página deve ser maior ou igual a 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("O tamanho da página deve estar entre 1 e 100.");

        RuleFor(x => x.Search)
            .MaximumLength(100)
            .When(x => x.Search is not null);

        RuleFor(x => x)
            .Must(x =>
            !x.MinAveragePrice.HasValue ||
            !x.MaxAveragePrice.HasValue ||
            x.MinAveragePrice <= x.MaxAveragePrice)
            .WithMessage("O preço mínimo não pode ser maior que o preço máximo.");
    }
}
