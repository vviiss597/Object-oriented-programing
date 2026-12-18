using System.Net;
using System.Net.Http.Json;
using Frontend.Web.Models;

namespace Frontend.Web.Services;

//sent Http request(get, post, put, delete) to backend api
public class SongApiClient
{
    //Encapsulation
    private readonly HttpClient client;

    //Constructor --> name is same as class and no return/ void
    //when each new object is set it will automatically start excuting
    public SongApiClient(HttpClient httpClient)
    {
        //for using in other part of the code
        //httpClient --> only exist in tis constructor
        client = httpClient;
    }
    
    //Method:
    // sent get request
    // checks for a successful status
    // successful --> deserializes the JSON value
    // null value --> empty list
    public async Task<List<Song>> GetAllAsync()
    {
        return await client.GetFromJsonAsync<List<Song>>("api/songs")
            ?? new List<Song>();
    }

    public async Task<Song?> GetByIdAsync(int id)
    {
        using var response = await client.GetAsync($"api/songs/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Song>();
    }

    public async Task<Song> CreateAsync(Song song)
    {
        using var response = await client.PostAsJsonAsync("api/songs", song);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Song>()
            ?? throw new HttpRequestException("The API returned no created song.");
    }

    public async Task<bool> UpdateAsync(int id, Song song)
    {
        using var response = await client.PutAsJsonAsync($"api/songs/{id}", song);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var response = await client.DeleteAsync($"api/songs/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<List<Song>> SearchAsync(string query)
    {
        var encodedQuery = Uri.EscapeDataString(query);

        return await client.GetFromJsonAsync<List<Song>>(
            $"api/songs/search?query={encodedQuery}")
            ?? new List<Song>();
    }


}