namespace GazpromBackendTest.Application.Queries;

public class SearchOffersQueryValidator : AbstractValidator<SearchOffersQuery>
{
    private const int MaxLength = 100;

    public SearchOffersQueryValidator()
    {
        RuleFor(x => x.Brand)
            .MaximumLength(MaxLength)
            .WithMessage($"Brand must be at most {MaxLength} characters.");

        RuleFor(x => x.Model)
            .MaximumLength(MaxLength)
            .WithMessage($"Model must be at most {MaxLength} characters.");

        RuleFor(x => x.SupplierName)
            .MaximumLength(MaxLength)
            .WithMessage($"SupplierName must be at most {MaxLength} characters.");

        RuleFor(x => x)
            .Must(x =>
                !string.IsNullOrWhiteSpace(x.Brand) ||
                !string.IsNullOrWhiteSpace(x.Model) ||
                !string.IsNullOrWhiteSpace(x.SupplierName)
            )
            .WithMessage("At least one of Brand, Model or SupplierName must be provided.");
    }
}