using Backend.Api.Models;

namespace Backend.Api.Services;

//Interface :
// Is a contract that defines what a class must do,
// without specifying how it does it.

//a class can implement mutiple interfaces
//no variables only contain constants

//define all function names
public interface ISongService
{
    // <IEnumerable> --> list
    // <Song> --> Generics : limit the list can only contain Song

    //Task --> Asynchronous & await
    Task<IEnumerable<Song>> GetAllAsync();
    Task<Song?> GetByIdAsync(int id);
    Task<Song> AddAsync(Song song);
    Task<bool> DeleteAsync(int id); //return true or false
    Task<Song?> UpdateAsync(int id, Song song);
    Task <IEnumerable<Song>> SearchAsync(string term);
}