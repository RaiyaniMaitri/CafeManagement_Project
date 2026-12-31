using API_CM.Models;
using FluentValidation;

namespace API_CM.Validators
{
    public class OrderValidator : AbstractValidator<OrderModel>
    {
        public OrderValidator()
        {
            RuleFor(x => x.UserId)
                .NotNull().WithMessage("User is required.");

            RuleFor(x => x.OrderType)
                .NotEmpty().WithMessage("Order type is required.")
                .MaximumLength(50).WithMessage("Order type must not exceed 50 characters.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required.")
                .MaximumLength(50).WithMessage("Status must not exceed 50 characters.");

            RuleFor(x => x.TotalAmount)
                .NotNull().WithMessage("Total amount is required.")
                .GreaterThanOrEqualTo(0).WithMessage("Total amount must be a non-negative value.");

            RuleFor(x => x.PaymentMethod)
                .NotEmpty().WithMessage("Payment method is required.")
                .MaximumLength(50).WithMessage("Payment method must not exceed 50 characters.");

            RuleFor(x => x.OrderedAt)
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("OrderedAt cannot be a future date.")
                .When(x => x.OrderedAt.HasValue);

        }
    }
    
}
