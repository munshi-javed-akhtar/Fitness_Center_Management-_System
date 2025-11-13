using FluentValidation;
using FitnessCenter.Core.Dtos;

namespace FitnessCenter.Application.Validators
{
    public class CreateExpenseDtoValidator : AbstractValidator<CreateExpenseDto>
    {
        public CreateExpenseDtoValidator()
        {
            RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
            RuleFor(x => x.Category).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.Date).LessThanOrEqualTo(System.DateTime.UtcNow).WithMessage("Date cannot be in the future");
        }
    }
}
