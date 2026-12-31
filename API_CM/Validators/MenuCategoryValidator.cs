using API_CM.Models;
using FluentValidation;


namespace API_CM.Validators
{
    public class MenuCategoryValidator : AbstractValidator<MenuCategoryModel>
    {
        public MenuCategoryValidator() 
        {

            RuleFor(x => x.MenuCategoryType)
                .NotEmpty().WithMessage("Menu category type is required.")
                .MaximumLength(100).WithMessage("Menu category type must not exceed 100 characters.");

            RuleFor(x => x.CreatedAt)
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("CreatedAt cannot be a future date.")
                .When(x => x.CreatedAt.HasValue);

            RuleFor(x => x.UserId)
                .NotNull().WithMessage("User is required.");

        }
    }
}
