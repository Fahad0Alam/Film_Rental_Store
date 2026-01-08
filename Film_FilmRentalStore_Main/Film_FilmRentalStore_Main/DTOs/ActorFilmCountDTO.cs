namespace Film_FilmRentalStore_Main.DTOs
{
    public class ActorFilmCountDTO
    {
        public int ActorId { get; set; }
        public string Name { get; set; } = null!;
        public int FilmCount { get; set; }
    }
}
