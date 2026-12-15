using Backend.Api.Models;

namespace Backend.Api.Services;

public interface ISongService
{
    // <IEnumerable> --> list
    // <Song> --> Generics : limit the list can only contain Song
    Task<IEnumerable<Song>> GetAllAsync();
    Task<Song?> GetByIdAsync(int id);
    Task<Song> AddAsync(Song song);
    Task<bool> DeleteAsync(int id);
    Task<Song?> UpdateAsync(int id, Song song);
    Task <IEnumerable<Song>> SearchAsync(string term);
}