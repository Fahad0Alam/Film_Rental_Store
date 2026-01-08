using Film_FilmRentalStore_Main.DTOs;
using FluentValidation;

namespace Film_FilmRentalStore_Main.Validation
{
    public class ActorDTOValidator : AbstractValidator<ActorDTO>
    {

        public ActorDTOValidator()
        {
            RuleFor(a => a.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .MinimumLength(4).WithMessage("First name Length is less tha 4 characters")
                .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");

            RuleFor(a => a.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MinimumLength(4).WithMessage("Last name Length is less tha 4 characters")
                .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");

            RuleFor(a => a.LastUpdate)
                .NotEmpty().WithMessage("Last update is required.")
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Last update cannot be in the future.");

        }

        
    }
}
