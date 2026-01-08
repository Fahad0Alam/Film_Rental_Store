using Film_FilmRentalStore_Main.DTO;
using FluentValidation;

namespace Film_FilmRentalStore_Main.Validation
{
    public class RentalDTOValidator : AbstractValidator<RentalDTO>
    {
        public RentalDTOValidator()
        {
            RuleFor(rental => rental.CustomerId)
                .GreaterThan(0).WithMessage("Customer ID must be greater than zero.");

            RuleFor(rental => rental.RentalDate)
                .NotEmpty().WithMessage("Rental date is required.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Rental date cannot be in the future.");

            RuleFor(rental => rental.ReturnDate)
                .GreaterThan(rental => rental.RentalDate).WithMessage("Return date must be after the rental date.");
        }
    }
}
