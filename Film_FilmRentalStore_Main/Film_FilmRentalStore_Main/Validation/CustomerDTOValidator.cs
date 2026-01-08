using Film_FilmRentalStore_Main.DTOs;
using FluentValidation;

namespace Film_FilmRentalStore_Main.Validation
{
    public class CustomerDTOValidator : AbstractValidator<CustomerDTO>
    {
        public CustomerDTOValidator()
        {
            RuleFor(customer => customer.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MinimumLength(4).WithMessage("First name atleast 4 characters long")
            .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");
            

            RuleFor(customer => customer.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MinimumLength(4).WithMessage("First name atleast 4 characters long")
                .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");

            RuleFor(customer => customer.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");


            //RuleFor(customer => customer.Phone)
            //    .NotEmpty().WithMessage("Phone number is required.")
            //    .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Invalid phone number format.");

            //RuleFor(customer => customer.Username)
            //    .NotEmpty().WithMessage("Username is required.")
            //    .MaximumLength(50).WithMessage("Username cannot exceed 50 characters.");

            //RuleFor(customer => customer.Password)
            //    .NotEmpty().WithMessage("Password is required.")
            //    .MinimumLength(6).WithMessage("Password must be at least 6 characters long.")
            //    .When(customer => customer.Password != null);

            RuleFor(customer => customer.StoreId)
                .GreaterThan(0).WithMessage("Store ID must be greater than 0.");

            RuleFor(customer => customer.AddressId)
                .GreaterThan(0).WithMessage("Address ID must be greater than 0.");

            //RuleFor(customer => customer.RoleId)
            //    .GreaterThan(0).WithMessage("Role ID must be greater than 0.")
            //    .When(customer => customer.RoleId.HasValue);

            //RuleFor(customer => customer.City)
            //    .MaximumLength(100).WithMessage("City cannot exceed 100 characters.")
            //    .When(customer => !string.IsNullOrEmpty(customer.City));

            //RuleFor(customer => customer.Country)
            //    .MaximumLength(100).WithMessage("Country cannot exceed 100 characters.")
            //    .When(customer => !string.IsNullOrEmpty(customer.Country));
        }

    }
}
