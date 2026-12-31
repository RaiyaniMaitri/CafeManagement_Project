using API_CM.Models;
using FluentValidation;

namespace API_CM.Validators
{
    public class PaymentValidator : AbstractValidator<PaymentModel>
    {
        public PaymentValidator()
        {
            RuleFor(x => x.OrderId)
              .NotNull().WithMessage("Order is required.");

            RuleFor(x => x.AmountPaid)
                .NotNull().WithMessage("Amount paid is required.")
                .GreaterThan(0).WithMessage("Amount paid must be greater than 0.");

            RuleFor(x => x.PaymentMode)
                .NotEmpty().WithMessage("Payment mode is required.")
                .MaximumLength(50).WithMessage("Payment mode must not exceed 50 characters.");

            RuleFor(x => x.PaymentDate)
                .NotNull().WithMessage("Payment date is required.")
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("Payment date cannot be in the future.");

            RuleFor(x => x.CreatedAt)
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("Created date cannot be in the future.")
                .When(x => x.CreatedAt.HasValue);

            RuleFor(x => x.UserId)
                .NotNull().WithMessage("User is required.");

        }
    }
   
}
