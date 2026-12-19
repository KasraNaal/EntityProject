using System.Linq;
using FluentValidation;
using EntityProject.Domain.Entities;

namespace EntityProject.Application.FluentValidation;

public class CreatePersonValidator : AbstractValidator<Person>
{
    public CreatePersonValidator()
    {
        RuleFor(p => p.FirstName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("First Name is required!")
            .MinimumLength(3).WithMessage("Enter over 3 characters in First Name field.")
            .MaximumLength(20).WithMessage("Enter less than 20 characters in First Name field.")
            .Must(p => !p.Any(char.IsDigit)).WithMessage("Numbers are not allowed in First Name field.")
            .Must(p => !p.Contains('@') || p.Contains('#') || p.Contains('!') || p.Contains('$')).WithMessage("Special characters not allowed in First Name field.");

        RuleFor(p => p.LastName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Last Name is required!")
            .MinimumLength(3).WithMessage("Enter over 3 characters.")
            .MaximumLength(20).WithMessage("Enter less than 20 characters.")
            .Must(p => !p.Any(char.IsDigit)).WithMessage("Numbers are not allowed in Last Name field.")
            .Must(p => !p.Contains('@') || p.Contains('#') || p.Contains('!') || p.Contains('$')).WithMessage("Special characters not allowed");
    }
}
