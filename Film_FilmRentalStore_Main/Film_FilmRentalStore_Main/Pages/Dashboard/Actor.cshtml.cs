using Film_FilmRentalStore_Main.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FilmRentalStoreProject.Pages.Dashboard
{
    public class ActorModel : PageModel
    {
        private readonly FilmRentalStoreDatabaseContext _context;

        public ActorModel(FilmRentalStoreDatabaseContext context)
        {
            _context = context;
        }

        public List<Actor> Actors { get; set; } = new();
        public bool ShowTable { get; set; } = false;

        public async Task OnGetAsync(string? firstName, string? lastName)
        {
            IQueryable<Actor> query = _context.Actors;

            if (!string.IsNullOrWhiteSpace(firstName))
            {
                query = query.Where(a => a.FirstName.Contains(firstName));
                ShowTable = true;
            }
            else if (!string.IsNullOrWhiteSpace(lastName))
            {
                query = query.Where(a => a.LastName.Contains(lastName));
                ShowTable = true;
            }
            else if (Request.Query.Any())
            {
                // Get All Actors clicked
                ShowTable = true;
            }

            if (ShowTable)
            {
                Actors = await query.ToListAsync();
            }
        }
    }
}
