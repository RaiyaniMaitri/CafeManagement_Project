using API_CM.Models;
using FluentValidation;

namespace API_CM.Validators
{
    public class ReservationValidator : AbstractValidator<ReservationModel>
    {
        public ReservationValidator()
        {
            RuleFor(x => x.UserId)
                .NotNull().WithMessage("User is required.");

            RuleFor(x => x.TableNumber)
                .NotNull().WithMessage("Table number is required.")
                .GreaterThan(0).WithMessage("Table number must be greater than 0.");

            RuleFor(x => x.GuestsCount)
                .NotNull().WithMessage("Guests count is required.")
                .GreaterThan(0).WithMessage("Guests count must be greater than 0.")
                .LessThanOrEqualTo(20).WithMessage("Guests count must not exceed 20.");

            RuleFor(x => x.ReservationDate)
                .NotNull().WithMessage("Reservation date is required.")
                .GreaterThanOrEqualTo(DateTime.Today).WithMessage("Reservation date cannot be in the past.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required.")
                .MaximumLength(50).WithMessage("Status must not exceed 50 characters.");
        }
    }
}
