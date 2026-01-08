using Film_FilmRentalStore_Main.DTOs;
using FluentValidation;

namespace Film_FilmRentalStore_Main.Validation
{
    public class StoreValidator : AbstractValidator<StoreDTO>
    {
        public StoreValidator()
        {
            RuleFor(store => store.ManagerStaffId)
                .GreaterThan(0).WithMessage("Manager Staff ID must be greater than zero.");

            RuleFor(store => store.AddressId)
                .GreaterThan(0).WithMessage("Address ID must be greater than zero.");

            RuleFor(store => store.LastUpdate)
                .NotEmpty().WithMessage("Last update date is required.")
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Last update date cannot be in the future.");

            

        }
    }
}