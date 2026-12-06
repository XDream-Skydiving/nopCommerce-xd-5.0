using FluentValidation;

namespace Nop.Plugin.Misc.RigManagement.Models.Validation
{
    public class AddRigComponentValidator : AbstractValidator<ViewRigComponentModel>
    {
        public AddRigComponentValidator()
        {
            RuleFor(x => x.OwnerType).NotEmpty().NotNull().WithMessage("Please ensure Owner is not empty.");
            RuleFor(x => x.ComponentTypeId).NotEmpty().NotNull().WithMessage("Please ensure Component Type is not empty.");
            RuleFor(x => x.ModelName).NotEmpty().NotNull().WithMessage("Please ensure Model Name is not empty.");
            RuleFor(x => x.ModelSizeType).NotEmpty().NotNull().WithMessage("Please ensure Make / Size / Type is not empty.");
        }
    }
}