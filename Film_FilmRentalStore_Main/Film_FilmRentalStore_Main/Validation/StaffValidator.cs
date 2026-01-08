using Film_FilmRentalStore_Main.DTOs;
using FluentValidation;

namespace Film_FilmRentalStore_Main.Validation
{
    public class StaffValidator : AbstractValidator<StaffDTO>
    {
        public StaffValidator()
        {
            RuleFor(staff => staff.FirstName)
                 .NotEmpty().WithMessage("First name is required.")
                 .MinimumLength(4).WithMessage("First name should have atleast 4 characters.")
                 .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");

            RuleFor(staff => staff.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MinimumLength(4).WithMessage("Last name should have atleast 4 characters.")
                .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");

            RuleFor(staff => staff.AddressId)
                .GreaterThan(0).WithMessage("Address ID must be greater than 0.");

            RuleFor(staff => staff.Email)
                .EmailAddress().WithMessage("Invalid email format.")
                .MaximumLength(100).WithMessage("Email cannot exceed 50 characters.")
                .When(staff => !string.IsNullOrEmpty(staff.Email));

            RuleFor(staff => staff.StoreId)
                .GreaterThan(0).WithMessage("Store ID must be greater than 0.");

        





            RuleFor(staff => staff.LastUpdate)
                .NotEmpty().WithMessage("Last update is required.");

            //RuleFor(staff => staff.RoleId)
            //    .GreaterThan(0).WithMessage("Role ID must be greater than 0.")
            //    .When(staff => staff.RoleId.HasValue);

            //RuleFor(staff => staff.Phone)
            //    .MaximumLength(15).WithMessage("Phone number cannot exceed 15 characters.")
            //    .When(staff => !string.IsNullOrEmpty(staff.Phone));

            //RuleFor(staff => staff.City)
            //    .MaximumLength(50).WithMessage("City cannot exceed 50 characters.")
            //    .When(staff => !string.IsNullOrEmpty(staff.City));

            //RuleFor(staff => staff.Country)
            //    .MaximumLength(50).WithMessage("Country cannot exceed 50 characters.")
            //    .When(staff => !string.IsNullOrEmpty(staff.Country));
        }
    }
}