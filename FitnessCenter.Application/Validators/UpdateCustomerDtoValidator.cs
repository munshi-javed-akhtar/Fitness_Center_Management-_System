using FluentValidation;
using FitnessCenter.Core.Dtos;

namespace FitnessCenter.Application.Validators
{
    public class UpdateCustomerDtoValidator : AbstractValidator<UpdateCustomerDto>
    {
        public UpdateCustomerDtoValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(x => x.Contact).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Address).NotEmpty().MaximumLength(500);
            RuleFor(x => x.DateOfBirth).LessThan(System.DateTime.UtcNow).WithMessage("DateOfBirth must be in the past");
        }
    }
}
