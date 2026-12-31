using API_CM.Models;
using FluentValidation;

namespace API_CM.Validators
{
    public class OrderItemValidator : AbstractValidator<OrderItemModel>
    {
        public OrderItemValidator()
        {
            RuleFor(x => x.OrderId)
                .NotNull().WithMessage("Order is required.");

            RuleFor(x => x.MenuItemId)
                .NotNull().WithMessage("Menu item is required.");

            RuleFor(x => x.Quantity)
                .NotNull().WithMessage("Quantity is required.")
                .GreaterThan(0).WithMessage("Quantity must be greater than 0.");

            RuleFor(x => x.Price)
                .NotNull().WithMessage("Price is required.")
                .GreaterThanOrEqualTo(0).WithMessage("Price must be a non-negative value.");

            RuleFor(x => x.CreatedAt)
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("Created date cannot be in the future.")
                .When(x => x.CreatedAt.HasValue);

            RuleFor(x => x.UserId)
                .NotNull().WithMessage("User is required.");
        }
    }
}
