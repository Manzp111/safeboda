using SafeBoda.Core;

namespace SafeBoda.Application.validators;
using FluentValidation;
using  SafeBoda.Application.validators;

public class RegisterValidator:AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(x=>x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email is invalid please correct it");
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long")
            .Matches("[A-Z]").WithMessage("Password must contain at least 1 uppercase letter")
            .Matches("[0-9]").WithMessage("Password must contain at least 1 number")
            .Matches("[a-z]").WithMessage("Password must contain at least 1 lowercase letter")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least 1 uppercase letter");
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First is required")
            .Must(StartWithCapital).WithMessage("First name must start with capital letter");
        
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("last is required")
            .Must(StartWithCapital).WithMessage("lst name must start with capital letter");

    }
    private bool StartWithCapital(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        return char.IsUpper(name[0]);
    }
    
    
}