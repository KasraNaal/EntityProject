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
            .NotEmpty().WithMessage("This field is required!")
            .MinimumLength(3).WithMessage("Enter over 3 characters.")
            .MaximumLength(20).WithMessage("Enter less than 20 characters.")
            //.Must(u => !u.Any(char.IsDigit)).WithMessage("Didits are not allowed.")
            .Must(u => !u.Contains('@') || u.Contains('#') || u.Contains('!') || u.Contains('$')).WithMessage("Special characters not allowed");

        RuleFor(u => u.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("This field is required!")
            .MinimumLength(8).WithMessage("Enter over 8 characters.")
            .MaximumLength(30).WithMessage("Enter less than 30 characters.")
            .Must(u => u.Any(char.IsUpper)).WithMessage("Enter a upper letter.")
            .Must(u => u.Any(char.IsLower)).WithMessage("Enter a lower letter.")
            .Must(u => u.Any(char.IsDigit)).WithMessage("Enter a digit.")
            .Must(u => u.Contains('@') || u.Contains('#') || u.Contains('!') || u.Contains('$')).WithMessage("Enter @, # or !.");
    }
}
