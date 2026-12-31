using FluentValidation;
using API_CM.Models;


namespace API_CM.Validators
{
    public class InventoryValidator : AbstractValidator<InventoryModel>
    {
        public InventoryValidator() 
        {
            RuleFor(x => x.ItemName)
              .NotEmpty().WithMessage("Item name is required.")
              .MaximumLength(100).WithMessage("Item name must not exceed 100 characters.");

            RuleFor(x => x.Quantity)
                .NotNull().WithMessage("Quantity is required.")
                .GreaterThanOrEqualTo(0).WithMessage("Quantity must be zero or greater.");

            RuleFor(x => x.Unit)
                .NotEmpty().WithMessage("Unit is required.")
                .MaximumLength(50).WithMessage("Unit must not exceed 50 characters.");

            RuleFor(x => x.SupplierName)
                .NotEmpty().WithMessage("Supplier name is required.")
                .MaximumLength(100).WithMessage("Supplier name must not exceed 100 characters.");

            RuleFor(x => x.LastUpdated)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Last updated cannot be in the future.")
                .When(x => x.LastUpdated.HasValue);

            RuleFor(x => x.CreatedAt)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Created date cannot be in the future.")
                .When(x => x.CreatedAt.HasValue);

            RuleFor(x => x.UserId)
                .NotNull().WithMessage("User is required.");

        }
    }
}
