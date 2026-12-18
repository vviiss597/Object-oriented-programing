using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages.Songs;

public class CreateModel : PageModel
{
    private readonly SongApiClient _songs; //field--> private 

    public CreateModel(SongApiClient songs) //constructor
    {
        _songs = songs;
    }

    [BindProperty] //automatically matches input field
    public Song Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            //./Details-->Index : jump back to home after create
            Input.Id = 0;
            var created = await _songs.CreateAsync(Input);
            return RedirectToPage("./Index", new { id = created.Id });
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty,
                "The request could not be completed. Check the playlist before trying again.");
            return Page();
        }
    }
}
