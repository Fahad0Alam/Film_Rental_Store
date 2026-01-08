using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class LoginModel : PageModel
{
    [BindProperty]
    public string Username { get; set; }

    [BindProperty]
    public string Password { get; set; }

    public string ErrorMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        var client = new HttpClient();

        var response = await client.PostAsJsonAsync(
            "https://localhost:7082/api/auth/login",
            new { username = Username, password = Password }
        );

        if (!response.IsSuccessStatusCode)
        {
            ErrorMessage = "Invalid username or password";
            return Page();
        }

        var json = await response.Content.ReadAsStringAsync();
        var token = JsonDocument.Parse(json)
                                .RootElement
                                .GetProperty("token")
                                .GetString();

        // Store JWT
        HttpContext.Session.SetString("JWT", token);

        return RedirectToPage("/Dashboard/Index");
    }
}

