using Backend.Api.Models;
using Backend.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

//Api
//define URL Routing and receive call from frontend 
// and call Service to manage and return JASON
namespace Backend.Api.Endpoints;

public static class SongEndpoints
{
    public static IEndpointRouteBuilder MapSongEndpoints(this IEndpointRouteBuilder app)
    {
        // 1. Get all song
        app.MapGet("/api/songs", async (ISongService songService) =>
        {
            var songs = await songService.GetAllAsync();
            return Results.Ok(songs);
        });

        // 2. Get song by id
        app.MapGet("/api/songs/{id:int}", async (int id, ISongService songService) =>
        {
            var song = await songService.GetByIdAsync(id);
            return song is null ? Results.NotFound() : Results.Ok(song);
        });

        // 3. Add song
        app.MapPost("/api/songs", async (Song song, ISongService songService) =>
        {
            if (song is null)
            {
                return Results.BadRequest();
            }

            var createdSong = await songService.AddAsync(song);
            return Results.Created($"/api/songs/{createdSong.Id}", createdSong);
        });

        // 4. Delete song
        app.MapDelete("/api/songs/{id:int}", async (int id, ISongService songService) =>
        {
            var wasDeleted = await songService.DeleteAsync(id);
            return wasDeleted ? Results.NoContent() : Results.NotFound();
        });

        // 5. Update song
        app.MapPut("/api/songs/{id:int}", async (int id, Song song, ISongService songService) =>
        {
            var updatedSong = await songService.UpdateAsync(id, song);
            return updatedSong is null ? Results.NotFound() : Results.Ok(updatedSong);
        });

        // 6. Search song
        app.MapGet("/api/songs/search", async (string query, ISongService songService) =>
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Results.BadRequest("The search term is required.");
            }

            var songs = await songService.SearchAsync(query);
            return Results.Ok(songs);
        });

        return app;
    }
}
