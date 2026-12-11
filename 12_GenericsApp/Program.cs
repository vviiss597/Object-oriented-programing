using System.Runtime.Intrinsics.Arm;
using GenericsApp.Data;
using GenericsApp.Models;

var s1 = new Student(1, "Ann", 20);
var s2 = new Student(2, "Sam", 24);
var s3 = new Student(3, "Kim", 19);

var students = new InMemoryRepository<Student>();
students.Add(s1);
students.Add(s2);
students.Add(s3);
Console.WriteLine($"Students: {students.GetAll().Count}");

foreach (var s in students.GetAll())
{
    Console.WriteLine(s);
}
var products = new InMemoryRepository<Product>();
products.Add(new Product(1, "Keyboard", 49.90m));
products.Add(new Product(2, "Monitor", 199.99m));

foreach (var k in products.GetAll())
{
    Console.WriteLine(k);
}

