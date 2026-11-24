namespace ZORGATH.WebPortal.API.Validators;

public class PasswordValidator : AbstractValidator<string>
{
    public PasswordValidator()
    {
        RuleFor(password => password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Password Must Not Be Empty")
            .MinimumLength(PortalPasswordLimits.MinimumLength)
            .WithMessage($"Password Must Be At Least {PortalPasswordLimits.MinimumLength} Characters Long");
    }
}
