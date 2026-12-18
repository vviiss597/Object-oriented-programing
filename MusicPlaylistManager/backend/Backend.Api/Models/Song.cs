namespace Backend.Api.Models;

//to define how data look like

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

//abstract : in parent class don't need to write method
            //each children class must override it 
    // if properties add abstract, than it must be abstract class
//virtual : in parent class can give a method
            //and children can choose to use it or override it
