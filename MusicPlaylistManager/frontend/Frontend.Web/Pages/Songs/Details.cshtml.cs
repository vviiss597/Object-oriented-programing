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

    public Song? Item { get; private set; }
    public string? ErrorMessage { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            Item = await _songs.GetByIdAsync(id);
            return Item is null ? NotFound() : Page();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "Song details could not be loaded. Please try again later.";
            return Page();
        }
    }
}
