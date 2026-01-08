using System.ComponentModel.DataAnnotations;

namespace Film_FilmRentalStore_Main.DTOs
{
    public class ActorDTO
    {

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public DateTime LastUpdate { get; set; }
    }
}
