using Film_FilmRentalStore.DTOS;
using Film_FilmRentalStore_Main.DTOs;

namespace Film_FilmRentalStore_Main.Repositories.ActorR
{
    public interface IActorRepository
    {
        Task AddActorAsync(ActorDTO actorDto);
        Task<IEnumerable<ActorDTO>> GetActorsByLastNameAsync(string lastName);
        Task<IEnumerable<ActorDTO>> GetActorsByFirstNameAsync(string firstName);
        Task UpdateActorLastNameAsync(int id, string lastName);
        Task UpdateActorFirstNameAsync(int id, string firstName);
        Task<IEnumerable<FilmDTO>> GetFilmsByActorIdAsync(int actorId);
        Task AssignFilmToActorAsync(int actorId, FilmDTO filmDto);
        Task<List<ActorFilmCountDTO>> GetTopTenActorsByFilmCountAsync();
        
    }
}
