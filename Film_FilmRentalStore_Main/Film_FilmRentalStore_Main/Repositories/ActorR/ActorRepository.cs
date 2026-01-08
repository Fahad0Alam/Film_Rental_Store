using AutoMapper;
using Film_FilmRentalStore.DTOS;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Film_FilmRentalStore_Main.Repositories.ActorR
{
    public class ActorRepository : IActorRepository 
    {
        private readonly FilmRentalStoreDatabaseContext _context;
        private readonly IMapper _mapper;

        public ActorRepository(FilmRentalStoreDatabaseContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task AddActorAsync(ActorDTO actorDto)
        {
            var actor = _mapper.Map<Actor>(actorDto);
            await _context.Actors.AddAsync(actor);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ActorDTO>> GetActorsByLastNameAsync(string lastName)
        {
            var actors = await _context.Actors
                .Where(a => a.LastName == lastName)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ActorDTO>>(actors);
        }

        public async Task<IEnumerable<ActorDTO>> GetActorsByFirstNameAsync(string firstName)
        {
            var actors = await _context.Actors
                .Where(a => a.FirstName == firstName)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ActorDTO>>(actors);
        }

        public async Task UpdateActorLastNameAsync(int id, string lastName)
        {
            var actor = await _context.Actors.FindAsync(id);
            if (actor != null)
            {
                actor.LastName = lastName;
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateActorFirstNameAsync(int id, string firstName)
        {
            var actor = await _context.Actors.FindAsync(id);
            if (actor != null)
            {
                actor.FirstName = firstName;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<FilmDTO>> GetFilmsByActorIdAsync(int actorId)
        {
            var films = await _context.Films
                .Where(f => f.FilmActors.Any(fa => fa.ActorId == actorId))
                .ToListAsync();

            return _mapper.Map<List<FilmDTO>>(films);
        }

        public async Task AssignFilmToActorAsync(int actorId, FilmDTO filmDto)
        {
            // Always create a new film
            var film = _mapper.Map<Film>(filmDto);
            await _context.Films.AddAsync(film);
            await _context.SaveChangesAsync();

            // Create a new FilmActor entry to link the actor and film
            var filmActor = new FilmActor
            {
                ActorId = actorId,
                FilmId = film.FilmId,
                LastUpdate = DateTime.UtcNow
            };

            await _context.FilmActors.AddAsync(filmActor);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ActorFilmCountDTO>> GetTopTenActorsByFilmCountAsync()
        {
            return await _context.Actors
                .Select(a => new ActorFilmCountDTO
                {
                    ActorId = a.ActorId,
                    Name = a.FirstName + " " + a.LastName,
                    FilmCount = a.FilmActors.Count
                })
                .OrderByDescending(a => a.FilmCount)
                .Take(10)
                .ToListAsync();
        }
    }
}
