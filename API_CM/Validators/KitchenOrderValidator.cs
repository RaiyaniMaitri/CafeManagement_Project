using API_CM.Models;
using FluentValidation;

namespace API_CM.Validators
{
    public class KitchenOrderValidator : AbstractValidator<KitchenOrderModel>
    {
        public KitchenOrderValidator()
        {

            RuleFor(x => x.OrderId)
                .NotNull().WithMessage("Order is required.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required.")
                .MaximumLength(50).WithMessage("Status must not exceed 50 characters.");

            RuleFor(x => x.UpdatedAt)
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("UpdatedAt cannot be a future date.")
                .When(x => x.UpdatedAt.HasValue);

            RuleFor(x => x.UserId)
                .NotNull().WithMessage("User is required.");

        }
    }
    
}





