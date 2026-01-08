using Film_FilmRentalStore.DTOS;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;

namespace Film_FilmRentalStore.Repositories.FilmR
{
    public interface IFilmRepository
    {
        IEnumerable<FilmDTO> GetAllFilms();
        Task AddFilmAsync(FilmDTO filmDto);
        Task<IEnumerable<FilmDTO>> GetFilmsByTitleAsync(string title);
        Task<IEnumerable<FilmDTO>> GetFilmsByYearAsync(int year);
        Task<IEnumerable<FilmDTO>> GetFilmsByRentalDurationGreaterThanAsync(int rentalDuration);
        Task<IEnumerable<FilmDTO>> GetFilmsByRentalRateGreaterThanAsync(decimal rentalRate);
        Task<IEnumerable<FilmDTO>> GetFilmsByLengthGreaterThanAsync(int length);
        Task<IEnumerable<FilmDTO>> GetFilmsByRentalDurationLessThanAsync(int rentalDuration);
        Task<IEnumerable<FilmDTO>> GetFilmsByRentalRateLessThanAsync(decimal rentalRate);
        Task<IEnumerable<FilmDTO>> GetFilmsByLengthLessThanAsync(int length);
        Task<IEnumerable<FilmDTO>> GetFilmsBetweenYearsAsync(int fromYear, int toYear);
        //Task<IEnumerable<FilmDTO>> GetFilmsByRatingLessThanAsync(decimal rating);
        Task<IEnumerable<FilmDTO>> GetFilmsByRatingGreaterThanAsync(decimal rating);
        Task<IEnumerable<FilmDTO>> GetFilmsByLanguageAsync(string language);
        Task<IEnumerable<FilmCountByYearDTO>> GetFilmCountByYearAsync();
        Task<IEnumerable<ActorDTO>> GetActorsByFilmIdAsync(int filmId);
        Task<IEnumerable<FilmDTO>> GetFilmsByCategoryAsync(string categoryName);

        Task AssignActorToFilmAsync(int filmId, ActorDTO actorDto);
        Task UpdateFilmTitleAsync(int id, string title);
        Task UpdateFilmReleaseYearAsync(int id, int releaseYear);
        Task UpdateFilmRentalDurationAsync(int id, byte rentalDuration);
        Task UpdateFilmRentalRateAsync(int id, decimal rentalRate);
        Task UpdateFilmRatingAsync(int id, int rating);
        Task UpdateFilmLanguageAsync(int id, string languageName);
        Task UpdateFilmCategoryAsync(int id, string categoryName);
        Task<bool> UpdateFilmRatingAsync(int id, string mapped);
        Task<IEnumerable<Film?>> GetFilmByIdAsync(int id);
    }

    public class FilmCountByYearDTO
    {
        public string Year { get; internal set; }
        public int Count { get; internal set; }
    }
}

