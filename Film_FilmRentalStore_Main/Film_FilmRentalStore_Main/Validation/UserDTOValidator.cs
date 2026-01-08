using Film_FilmRentalStore_Main.DTOs;
using FluentValidation;

namespace Film_FilmRentalStore_Main.Validation
{
    public class UserDTOValidator : AbstractValidator<UserDTO>
    {
        public UserDTOValidator()
        {

            RuleFor(user => user.UserName)
            .NotEmpty().WithMessage("Username is required.")
            .MinimumLength(2).WithMessage("Username must be at least 4 characters long.")
            .MaximumLength(20).WithMessage("Username cannot exceed 20 characters.");
            
            RuleFor(user => user.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");

            RuleFor(user => user.RoleId)
                .InclusiveBetween(1, 3).WithMessage("Invalid RoleId, Valid Roles Are (1, Admin),(2,Clerk),(3,User)");
        }
    }
}
