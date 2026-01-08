using AutoMapper;
using Film_FilmRentalStore.DTOS;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Microsoft.EntityFrameworkCore;

namespace Film_FilmRentalStore.Repositories.FilmR
{
    public class FilmRepository : IFilmRepository
    {
        private readonly FilmRentalStoreDatabaseContext _context;
        private readonly IMapper _mapper;

        public FilmRepository(FilmRentalStoreDatabaseContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public IEnumerable<FilmDTO> GetAllFilms()
        {
            return _context.Films.Select(f => new FilmDTO
            {
                FilmId = f.FilmId,
                Title = f.Title,
                Description = f.Description,
                ReleaseYear = int.Parse(f.ReleaseYear),
                LanguageId = f.LanguageId,
                OriginalLanguageId = f.OriginalLanguageId,
                RentalDuration = f.RentalDuration,
                RentalRate = f.RentalRate,
                Length = f.Length,
                ReplacementCost = f.ReplacementCost,
                Rating = f.Rating,
                SpecialFeatures = f.SpecialFeatures,
                LastUpdate = f.LastUpdate
            }).ToList();
        }

        public async Task AddFilmAsync(FilmDTO filmDto)
        {
            var film = _mapper.Map<Film>(filmDto);
            await _context.Films.AddAsync(film);
            await _context.SaveChangesAsync();
        }


        public async Task<IEnumerable<FilmDTO>> GetFilmsByTitleAsync(string title)
        {
            var films = await _context.Films
                .Where(f => f.Title == title)
                .ToListAsync();
            return _mapper.Map<IEnumerable<FilmDTO>>(films);
        }


        public async Task<IEnumerable<FilmDTO>> GetFilmsByYearAsync(int year)
        {
            var films = (await _context.Films.ToListAsync())
                .Where(f => int.Parse(f.ReleaseYear) == year);
            return _mapper.Map<IEnumerable<FilmDTO>>(films);
        }


        public async Task<IEnumerable<FilmDTO>> GetFilmsByRentalDurationGreaterThanAsync(int rentalDuration)
        {
            var films = await _context.Films
            .Where(f => f.RentalDuration > rentalDuration)
                .ToListAsync();
            return _mapper.Map<IEnumerable<FilmDTO>>(films);
        }

        public async Task<IEnumerable<FilmDTO>> GetFilmsByRentalRateGreaterThanAsync(decimal rentalRate)
        {
            var films = await _context.Films
            .Where(f => f.RentalRate > rentalRate)
                .ToListAsync();
            return _mapper.Map<IEnumerable<FilmDTO>>(films);
        }

        public async Task<IEnumerable<FilmDTO>> GetFilmsByLengthGreaterThanAsync(int length)
        {
            var films = await _context.Films
            .Where(f => f.Length > length)
                .ToListAsync();
            return _mapper.Map<IEnumerable<FilmDTO>>(films);
        }

        public async Task<IEnumerable<FilmDTO>> GetFilmsByRentalDurationLessThanAsync(int rentalDuration)
        {
            var films = await _context.Films
                .Where(f => f.RentalDuration < rentalDuration)
                .ToListAsync();
            return _mapper.Map<IEnumerable<FilmDTO>>(films);
        }

        public async Task<IEnumerable<FilmDTO>> GetFilmsByRentalRateLessThanAsync(decimal rentalRate)
        {
            var films = await _context.Films
            .Where(f => f.RentalRate < rentalRate)
                .ToListAsync();
            return _mapper.Map<IEnumerable<FilmDTO>>(films);
        }

        public async Task<IEnumerable<FilmDTO>> GetFilmsByLengthLessThanAsync(int length)
        {
            var films = await _context.Films
            .Where(f => f.Length < length)
                .ToListAsync();
            return _mapper.Map<IEnumerable<FilmDTO>>(films);
        }

        public async Task<IEnumerable<FilmDTO>> GetFilmsBetweenYearsAsync(int fromYear, int toYear)
        {
            var films = (await _context.Films.ToListAsync())
                .Where(f => int.Parse(f.ReleaseYear) >= fromYear && int.Parse(f.ReleaseYear) <= toYear);
            return _mapper.Map<IEnumerable<FilmDTO>>(films);
        }

        /* public async Task<IEnumerable<FilmDTO>> GetFilmsByRatingLessThanAsync(string rating)
         {
             var films = await _context.Films
             .Where(f => f.Rating < rating)
                 .ToListAsync();
             return _mapper.Map<IEnumerable<FilmDTO>>(films);
         }*/

        public async Task<IEnumerable<FilmDTO>> GetFilmsByRatingGreaterThanAsync(decimal rating)
        {
            var films = await _context.Films
                .Where(f => int.Parse(f.Rating) > rating)
                .ToListAsync();
            return _mapper.Map<IEnumerable<FilmDTO>>(films);
        }

        public async Task<IEnumerable<FilmDTO>> GetFilmsByLanguageAsync(string language)
        {
            var films = await _context.Films
                .Include(f => f.Language) // ensure Language is loaded
                .Where(f => f.Language.Name.ToLower() == language.ToLower())
                .ToListAsync();

            return _mapper.Map<IEnumerable<FilmDTO>>(films);
        }


        public async Task<IEnumerable<FilmCountByYearDTO>> GetFilmCountByYearAsync()
        {
            var filmCounts = await _context.Films
                .GroupBy(f => f.ReleaseYear)
                .Select(g => new FilmCountByYearDTO
                {
                    Year = g.Key,
                    Count = g.Count()
                }).ToListAsync();
            return filmCounts;
        }

        public async Task<IEnumerable<ActorDTO>> GetActorsByFilmIdAsync(int filmId)
        {
            var actors = await _context.Actors
                .Where(a => a.FilmActors.Any(fa => fa.FilmId == filmId))
                .ToListAsync();
            return _mapper.Map<IEnumerable<ActorDTO>>(actors);
        }

        public async Task<IEnumerable<FilmDTO>> GetFilmsByCategoryAsync(string categoryName)
        {
            var films = await _context.FilmCategories
                .Include(fc => fc.Film)
                .Include(fc => fc.Category)
                .Where(fc => fc.Category.Name.ToLower() == categoryName.ToLower())
                .Select(fc => fc.Film)
                .ToListAsync();

            return _mapper.Map<IEnumerable<FilmDTO>>(films);
        }



        public async Task AssignActorToFilmAsync(int filmId, ActorDTO actorDto)
        {
            var actor = _mapper.Map<Actor>(actorDto);

            // Check if the actor already exists in the database
            var existingActor = await _context.Actors
                .FirstOrDefaultAsync(a => a.FirstName == actor.FirstName && a.LastName == actor.LastName);

            if (existingActor == null)
            {
                await _context.Actors.AddAsync(actor);
                await _context.SaveChangesAsync();
                existingActor = actor;
            }

            var film = await _context.Films.FindAsync(filmId);
            if (film != null)
            {
                // Check if the actor is already assigned to the film
                var existingFilmActor = await _context.FilmActors
                    .FirstOrDefaultAsync(fa => fa.FilmId == filmId && fa.ActorId == existingActor.ActorId);

                if (existingFilmActor == null)
                {
                    var filmActor = new FilmActor
                    {
                        FilmId = filmId,
                        ActorId = existingActor.ActorId
                    };

                    await _context.FilmActors.AddAsync(filmActor);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    // Optionally, you can handle the case where the actor is already assigned to the film
                    throw new InvalidOperationException("This actor is already assigned to the film.");
                }
            }
        }

        public async Task UpdateFilmTitleAsync(int id, string title)
        {
            var film = await _context.Films.FindAsync(id);
            if (film != null)
            {
                film.Title = title;
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateFilmReleaseYearAsync(int id, int releaseYear)
        {
            var film = await _context.Films.FindAsync(id);
            if (film != null)
            {
                film.ReleaseYear = releaseYear.ToString();
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateFilmRentalDurationAsync(int id, byte rentalDuration)
        {
            var film = await _context.Films.FindAsync(id);
            if (film != null)
            {
                film.RentalDuration = rentalDuration;
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateFilmRentalRateAsync(int id, decimal rentalRate)
        {
            var film = await _context.Films.FindAsync(id);
            if (film != null)
            {
                film.RentalRate = rentalRate;
                await _context.SaveChangesAsync();
            }
        }

        /*public async Task UpdateFilmRatingAsync(int id, int rating)
        {
            var film = await _context.Films.FindAsync(id);
            if (film != null)
            {
                film.Rating = rating.ToString();
                await _context.SaveChangesAsync();
            }
        }*/



        public async Task<bool> UpdateFilmRatingAsync(int id, string rating)
        {
            var film = await _context.Films.FindAsync(id);
            if (film != null)
            {
                film.Rating = rating; // directly assign the mapped string
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task UpdateFilmLanguageAsync(int filmId, string languageName)
        {
            var language = await _context.Languages
                .FirstOrDefaultAsync(l => l.Name.ToLower() == languageName.ToLower());

            if (language == null)
                throw new Exception($"Language '{languageName}' not found.");

            var film = await _context.Films.FindAsync(filmId);
            if (film == null)
                throw new Exception($"Film with ID {filmId} not found.");

            film.LanguageId = language.LanguageId;
            film.LastUpdate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }


        public async Task UpdateFilmCategoryAsync(int filmId, string categoryName)
        {
            // Find category by name (case-insensitive)
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Name.ToLower() == categoryName.ToLower());

            if (category == null)
                throw new Exception($"Category '{categoryName}' not found.");

            // Check if a FilmCategory entry already exists
            var filmCategory = await _context.FilmCategories
                .FirstOrDefaultAsync(fc => fc.FilmId == filmId);

            if (filmCategory != null)
            {
                // Remove the existing link
                _context.FilmCategories.Remove(filmCategory);
                await _context.SaveChangesAsync();
            }

            // Add new link with updated category
            var newFilmCategory = new FilmCategory
            {
                FilmId = filmId,
                CategoryId = category.CategoryId,
                LastUpdate = DateTime.UtcNow
            };

            await _context.FilmCategories.AddAsync(newFilmCategory);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Film?>> GetFilmByIdAsync(int id)
        {
            return (IEnumerable<Film?>)await _context.Films.FirstOrDefaultAsync(f => f.FilmId == id);
        }

        public Task UpdateFilmRatingAsync(int id, int rating)
        {
            throw new NotImplementedException();
        }
    }
}

