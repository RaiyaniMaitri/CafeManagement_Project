using API_CM.Models;
using FluentValidation;

namespace API_CM.Validators
{
    public class StaffScheduleValidator : AbstractValidator<StaffScheduleModel>
    {
        public StaffScheduleValidator()
        {
            RuleFor(x => x.StaffId)
                .NotNull().WithMessage("Staff ID is required.");

            RuleFor(x => x.ShiftDate)
                .NotNull().WithMessage("Shift date is required.")
                .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Shift date cannot be in the past.");

            RuleFor(x => x.ShiftStart)
                .NotNull().WithMessage("Shift start time is required.");

            RuleFor(x => x.ShiftEnd)
                .NotNull().WithMessage("Shift end time is required.")
                .GreaterThan(x => x.ShiftStart)
                .WithMessage("Shift end time must be after start time.");

        }
    }
}
