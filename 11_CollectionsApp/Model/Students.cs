namespace CollectionsApp.Models;

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public int Age { get; set; }
    public string Major { get; set; }

    public Student (int id, string fn, int age, string m)
    {
        Id = id;
        FullName = fn;
        Age = age;
        Major = m;
    }
    public override string ToString()
    {
        return $"n{Id}-{FullName}, { Age}, {Major}";
        
    }
}
