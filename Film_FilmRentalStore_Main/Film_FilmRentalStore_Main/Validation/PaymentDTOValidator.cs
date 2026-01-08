using Film_FilmRentalStore_Main.DTOs;
using FluentValidation;

namespace Film_FilmRentalStore_Main.Validation
{
    public class PaymentDTOValidator : AbstractValidator<PaymentDTO>
    {
        public PaymentDTOValidator()
        {
            RuleFor(x => x.CustomerId)
                 .GreaterThan(0).WithMessage("Customer ID must be greater than zero.");

            RuleFor(x => x.StaffId)
                .GreaterThan(0).WithMessage("Staff ID must be greater than zero.");

            RuleFor(x => x.RentalId)
                .GreaterThan(0).When(x => x.RentalId.HasValue).WithMessage("Rental ID must be greater than zero.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Amount must be greater than zero.");

            RuleFor(x => x.PaymentDate)
                .NotEmpty().WithMessage("Payment date is required.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Payment date cannot be in the future.");

            RuleFor(x => x.LastUpdate)
                .NotEmpty().WithMessage("Last update date is required.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Last update date cannot be in the future.");


        }
    }
}
