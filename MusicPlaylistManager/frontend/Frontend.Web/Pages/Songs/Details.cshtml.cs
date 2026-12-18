using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages.Songs;

public class DetailsModel : PageModel
{
    private readonly SongApiClient _songs;

    public DetailsModel(SongApiClient songs)
    {
        _songs = songs;
    }

    public Song? Item { get; private set; } //property--> with get; set;
    public string? ErrorMessage { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try //if exist an error--> throw to catch without moving on to next line
        {
            Item = await _songs.GetByIdAsync(id);
            //if null--> notfound() ; if not -->page()
            return Item is null ? NotFound() : Page();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "Song details could not be loaded. Please try again later.";
            return Page();
        }
    }
}
