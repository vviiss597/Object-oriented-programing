using System.Data;

namespace Backend.Api.Models;

//abstarct class : forbiden "var item = new BaseEntity();" 
public abstract class BaseEntity
{
    public int Id {get; set;}
    // DateTime.UtcNow --> after adding song it will get the UTC time automatically
    public DataSetDateTime AddDate {get; set;} = DateTime.UtcNow;
}