using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages.Songs;

public class EditModel : PageModel
{
    private readonly SongApiClient _songs;

    public EditModel(SongApiClient songs)
    {
        _songs = songs;
    }

    [BindProperty]
    public Song Input { get; set; } = new();

    public bool CanEdit { get; private set; }
    public string? ErrorMessage { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            var song = await _songs.GetByIdAsync(id);

            if (song is null)
            {
                return NotFound();
            }

            Input = song;
            CanEdit = true;
            return Page();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "The song could not be loaded for editing.";
            return Page();
        }
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        CanEdit = true;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            Input.Id = id;
            var updated = await _songs.UpdateAsync(id, Input);

            if (!updated)
            {
                return NotFound();
            }
            //./Details --> ./Index : jump back to home after edit
            return RedirectToPage("./Index", new { id });
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty,
                "The update could not be confirmed. Check the song details before trying again.");
            return Page();
        }
    }
}
