using EntityProject.Domain.Entities;
using FluentValidation;
using System.Linq;

namespace EntityProject.Application.FluentValidation;

public class CreateUserValidator : AbstractValidator<User>
{
    public CreateUserValidator()
    {
        RuleFor(u => u.UserName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("User Name is required!")
            .MinimumLength(3).WithMessage("Enter over 3 characters in User Name field.")
            .MaximumLength(20).WithMessage("Enter less than 20 characters in User Name field.")
            .Must(u => u.Any(char.IsDigit)).WithMessage("Didits are not allowed in User Name field.")
            .Must(u => !u.Contains('@') || u.Contains('#') || u.Contains('!') || u.Contains('$')).WithMessage("Special characters not allowed in User Name field.");

        RuleFor(u => u.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Password is required!")
            .MinimumLength(8).WithMessage("Enter over 8 characters in Password field.")
            .MaximumLength(30).WithMessage("Enter less than 30 characters in Password field.")
            .Must(u => u.Any(char.IsUpper)).WithMessage("Enter a upper letter in Password field.")
            .Must(u => u.Any(char.IsLower)).WithMessage("Enter a lower letter in Password field.")
            .Must(u => u.Any(char.IsDigit)).WithMessage("Enter a digit in Password field.")
            .Must(u => u.Contains('@') || u.Contains('#') || u.Contains('!') || u.Contains('$')).WithMessage("Enter @, # or ! in Password field.");
    }
}
