using eCommerce.UserServices.Core.DTO;
using FluentValidation;

namespace eCommerce.UserServices.Core.Validators;

public class RegisterRequestValidator: AbstractValidator<RegistrationRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("Username is required")
            .Length(1, 50).WithMessage("Person Name should be 1 to 50 characters long");

        RuleFor(x => x.Email).NotEmpty().WithMessage("email is required").EmailAddress().WithMessage("email is not valid");

        RuleFor(temp => temp.Password).NotEmpty().WithMessage("Password is required");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Invalid gender option");

    }
}
