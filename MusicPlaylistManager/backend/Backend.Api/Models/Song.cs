namespace Backend.Api.Models;

//abstract :
//can write or leave without writing the method
//own variables and constructor
//one class can only inheritage one abstract class
public abstract class BaseEntity
{
    public int Id { get; set; }
    
}

public class Song : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Artist { get; set; } = string.Empty;
    public string Album { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
}
