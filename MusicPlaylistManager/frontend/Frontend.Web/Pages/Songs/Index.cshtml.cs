using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages.Songs;

public class IndexModel : PageModel
{
    private readonly SongApiClient _songs;

    public IndexModel(SongApiClient songs)
    {
        _songs = songs;
    }

    [BindProperty(SupportsGet = true)]
    public string? Query { get; set; }
    public List<Song> Items {get; set;} = new();
    public string? ErrorMessage {get; private set;}
    public async Task OnGetAsync()
    {
        try
        {
            Query = Query?.Trim();
            Items = string.IsNullOrWhiteSpace(Query)
                ? await _songs.GetAllAsync()
                : await _songs.SearchAsync(Query);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "Song could not be loaded. Please try again later.";
        }
    }
}