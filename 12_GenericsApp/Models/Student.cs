namespace GenericsApp.Models;

public record Student(int Id, string FullName, int Age) : IEntity;

/*

no need to set public class
with get , set  and method in it

*/