using API_CM.Models;
using FluentValidation;

namespace API_CM.Validators
{
    public class WaitlistValidator : AbstractValidator<WaitlistModel>
    {
        public WaitlistValidator()
        {
            RuleFor(x => x.UserId)
                .NotNull().WithMessage("User is required.");

            RuleFor(x => x.GuestsCount)
                .NotNull().WithMessage("Guests count is required.")
                .GreaterThan(0).WithMessage("Guests count must be greater than 0.")
                .LessThanOrEqualTo(20).WithMessage("Guests count must not exceed 20.");

            RuleFor(x => x.AddedAt)
                .NotNull().WithMessage("AddedAt date is required.")
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("AddedAt date cannot be in the future.");
        }
    }
}
