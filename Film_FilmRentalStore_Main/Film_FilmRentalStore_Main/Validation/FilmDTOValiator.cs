using Film_FilmRentalStore.DTOS;
using Film_FilmRentalStore_Main.DTOs;
using FluentValidation;

namespace Film_FilmRentalStore.Validation
{
    public class FilmDTOValidator : AbstractValidator<FilmDTO>
    {
        public FilmDTOValidator()
        {
            RuleFor(film => film.Title)
             .NotEmpty().WithMessage("Title is required.")
             .MaximumLength(100).WithMessage("Title cannot be longer than 100 characters.");

            /* RuleFor(film => film.ReleaseYear)
                 .InclusiveBetween(1900, DateTime.Now.Year)
                 .WithMessage($"Release year must be between 1900 and {DateTime.Now.Year}.");
            */

            RuleFor(film => film.RentalRate)
                .GreaterThan(0).WithMessage("Rental rate must be greater than 0.");

            RuleFor(film => film.Length)
             .NotEmpty().WithMessage("Length is required.");


            // RuleFor(film => film.Rating)
            // .Must(r => r == null || (int.Parse(r) >= 1 && int.Parse(r) <= 10))
            //  .WithMessage("Rating must be between 1 and 10 when provided.");



            RuleFor(film => film.LanguageId)
    .NotEmpty().WithMessage("Language is required.");

            RuleFor(film => film.OriginalLanguageId)
                .NotEmpty().WithMessage("OriginalLanguageId is required.");
        }
    }

}
