using FluentValidation;
using FitnessCenter.Core.Dtos;

namespace FitnessCenter.Application.Validators
{
    public class CreateReminderDtoValidator : AbstractValidator<CreateReminderDto>
    {
        public CreateReminderDtoValidator()
        {
            RuleFor(x => x.Message).NotEmpty().MaximumLength(1000);
            RuleFor(x => x.Date).GreaterThan(System.DateTime.UtcNow).WithMessage("Reminder date must be in the future");
        }
    }
}
