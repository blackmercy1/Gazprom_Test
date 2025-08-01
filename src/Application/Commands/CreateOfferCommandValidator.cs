namespace GazpromBackendTest.Application.Commands;

public sealed class CreateOfferCommandValidator : AbstractValidator<CreateOfferCommand>
{
    public CreateOfferCommandValidator()
    {
        RuleFor(x => x.Brand)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Brand must be at most 100 characters.");

        RuleFor(x => x.Model)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Model must be at most 100 characters.");

        RuleFor(x => x.RegistrationDate)
            .NotEmpty()
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Registration date cannot be in the future.");

        RuleFor(x => x.SupplierId)
            .GreaterThan(0);
    }
}