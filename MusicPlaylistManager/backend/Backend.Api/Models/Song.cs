namespace Backend.ApiModels;

public class Song : BaseEntity
{
    public string Title {get; set;} = string.Empty;
    public string Artist {get; set;} = string.Empty;
    public string Album{get; set;} = string.Empty;
    public string Genre {get; set;} = string.Empty;
    public int DurationSeconds {get; set;}
}