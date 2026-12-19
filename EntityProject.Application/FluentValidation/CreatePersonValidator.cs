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
            .NotEmpty().WithMessage("This feild is required!")
            .MinimumLength(3).WithMessage("Enter over 3 characters.")
            .MaximumLength(20).WithMessage("Enter less than 20 characters.")
            //.Must(p => !p.Any(char.IsDigit)).WithMessage("Numbers are not allowed.")
            .Must(p => !p.Contains('@') || p.Contains('#') || p.Contains('!') || p.Contains('$')).WithMessage("Special characters not allowed");

        RuleFor(p => p.LastName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("This field is required!")
            .MinimumLength(3).WithMessage("Enter over 3 characters.")
            .MaximumLength(20).WithMessage("Enter less than 20 characters.")
            .Must(p => p.Any(char.IsDigit)).WithMessage("Numbers are not allowed.")
            .Must(p => !p.Contains('@') || p.Contains('#') || p.Contains('!') || p.Contains('$')).WithMessage("Special characters not allowed");
    }
}
