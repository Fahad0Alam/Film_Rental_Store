using Film_FilmRentalStore_Main.DTOs;
using FluentValidation;

namespace Film_FilmRentalStore_Main.Validation
{
    public class InventoryDTOValidator : AbstractValidator<InvDTO>
    {
        public InventoryDTOValidator()
        {
            RuleFor(x => x.FilmId).NotEmpty().WithMessage("Film ID is required.");
            RuleFor(x => x.StoreId).NotEmpty().WithMessage("Store ID is required.");

        }
    }
}

