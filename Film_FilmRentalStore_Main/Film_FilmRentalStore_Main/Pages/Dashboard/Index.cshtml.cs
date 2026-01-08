
using Microsoft.AspNetCore.Mvc.RazorPages;

public class DashboardModel : PageModel
{
    public string Username { get; set; } = "Admin";

    public void OnGet()
    {
        // later: read from claims/session
        Username = "Admin";
    }
}
