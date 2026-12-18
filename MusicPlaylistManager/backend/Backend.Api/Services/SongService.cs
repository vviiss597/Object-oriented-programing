using Backend.Api.Data;
using Backend.Api.Models;
using Microsoft.EntityFrameworkCore; //include (Add, Remove, FindAsync, Where, ToListAsnc, SaveChangesAsync)

//show how all function work like (method)
namespace Backend.Api.Services;

public class SongService : ISongService
{
    private readonly AppDbContext _context;
    
    //Constructor: for initialize
    public SongService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<Song>> GetAllAsync()
    {
        return await _context.Songs.ToListAsync();
    }

    public async Task<Song?> GetByIdAsync(int id)
    {
        return await _context.Songs.FindAsync(id);
    }
    public async Task<Song> AddAsync(Song song)
    {
        _context.Songs.Add(song);
        await _context.SaveChangesAsync();
        return song;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var song = await _context.Songs.FindAsync(id);

        if (song is null)
        {
            return false;
        }

        _context.Songs.Remove(song);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Song?> UpdateAsync(int id, Song song)
    {
        var existingSong = await _context.Songs.FindAsync(id);

        if (existingSong is null)
        {
            return null;
        }

        existingSong.Title = song.Title;
        existingSong.Artist = song.Artist;
        existingSong.Album = song.Album;
        existingSong.Genre = song.Genre;
        existingSong.ReleaseYear = song.ReleaseYear;

        await _context.SaveChangesAsync();
        return existingSong;
    }

    public async Task<IEnumerable<Song>> SearchAsync(string term)
    {
        //.Where(...) --> only remain the song which fit the condiction
        //s=> --> represent each song in the list
        // || (OR)
        return await _context.Songs
            .Where(s=> s.Title.Contains(term) || s.Artist.Contains(term))
            .ToListAsync();
    }
}