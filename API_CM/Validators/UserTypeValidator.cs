using API_CM.Models;
using FluentValidation;

namespace API_CM.Validators
{
    public class UserTypeValidator : AbstractValidator<UserTypeModel>
    {
        public UserTypeValidator() 
        {
            RuleFor(x => x.UserTypeId)
                .NotEmpty().WithMessage("User Type ID is required.")
                .GreaterThan(0).WithMessage("User Type ID must be greater than zero.");

            RuleFor(x => x.UserTypeName)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

            RuleFor(x => x.CreatedAt)
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("CreatedAt cannot be a future date.")
                .When(x => x.CreatedAt.HasValue);

        }
    }
}
