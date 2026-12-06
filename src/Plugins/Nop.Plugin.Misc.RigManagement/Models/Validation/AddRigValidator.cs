using FluentValidation;

namespace Nop.Plugin.Misc.RigManagement.Models.Validation
{
    public class AddRigValidator : AbstractValidator<AddRigModel>
    {
        public AddRigValidator()
        {
            RuleFor(x => x.RigName).NotEmpty().NotNull().WithMessage("Please ensure Rig Name is not empty.");
            RuleFor(x => x.RepackDueDate).NotEmpty().NotNull().WithMessage("Please ensure the Repack Due Date is not empty.");
            RuleFor(x => x.Notes).NotEmpty().NotNull().WithMessage("Please ensure the Notes is not empty.");
        }
    }
}