using API_CM.Models;
using FluentValidation;

namespace API_CM.Validators
{
    public class MenuItemValidator : AbstractValidator<MenuItemModel>
    {
        public MenuItemValidator() 
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Menu item name is required.")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.Description));

            RuleFor(x => x.Price)
                .NotNull().WithMessage("Price is required.")
                .GreaterThanOrEqualTo(0).WithMessage("Price must be a positive value.");

            RuleFor(x => x.MenuCategoryId)
                .NotNull().WithMessage("Menu category is required.");

            RuleFor(x => x.UserId)
                .NotNull().WithMessage("User is required.");

            RuleFor(x => x.IsAvailable)
                .NotNull().WithMessage("Availability must be specified.");

            RuleFor(x => x.CreatedAt)
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("Created date cannot be in the future.")
                .When(x => x.CreatedAt.HasValue);


        }

    }
}
