using CollectionsApp.Models;
using System.Linq;

Student s1 = new Student(101, "Ana Lopez", 20, "Computer Science");
Student s2 = new Student(102, "Carlos Ruiz", 22, "Mathematics");
Student s3 = new Student(103, "Elena Garcia", 19, "Physics");
Student s4 = new Student(104, "David Martínez", 21, "Chemistry");
Student s5 = new Student(105, "Maria Hernandez", 20, "Biology");

/*
List<Student> students = new List<Student>();
students.Add(s1);
students.Add(s2);
students.AddRange([ s3, s4 ]);

//count and get first student and last student
Console.WriteLine($"Student count: {students.Count}");
Console.WriteLine($"First student: {students[0]}");
Console.WriteLine($"Last student: {students[students.Count - 1]}");

//linq method to get first student and last student
Console.WriteLine($"First student: {students.First()}");
Console.WriteLine($"Last student: {students.Last()}");


//display all
Console.WriteLine("===========All students===========");
foreach (var s in students)
{
    Console.WriteLine(s);
}

//insert to the list index 1
students.Insert(1, s5);

//search an item from computer science major
Student? csStudent = students.Find(s => s.Major == "Computer Science");
// only show message if student is found
if (csStudent is not null)
{
    Console.WriteLine($"Found student: {csStudent}");
}

//search (FindAll) and sort (OrderBy --> Descending) and turn into list(ToList)
List  <Student> olderStudents = students
                            .FindAll(s => s.Age >20)
                            .OrderByDescending(s => s.Age)
                            .ToList();
Console.WriteLine("Older students:");
foreach (var s in olderStudents)
{
    Console.WriteLine(s);
}

//remove
students.RemoveAt(2);
Console.WriteLine("===========All students===========");
foreach (var s in students)
{
    Console.WriteLine(s);
}

//delete all
students.Clear();
Console.WriteLine(students.Count);
*/


Queue<Student> queue = new Queue<Student>();
queue.Enqueue(s1);
queue.Enqueue(s2);
queue.Enqueue(s3);

//count 
Console.WriteLine($"There are {queue.Count} students in the queue");

//peek (look at the first item in the queue without removing it)
Student first = queue.Peek();
    Console.WriteLine($"The first student who arrived is {first}");

Student processingStudent = queue.Dequeue();
Console.WriteLine($"Student {processingStudent} is being attended.");
Console.WriteLine($"There are {queue.Count} students in the queue");
queue.Clear();
Console.WriteLine($"There are {queue.Count} students in the queue");
queue.Enqueue(s4);
queue.Enqueue(s5);

while (queue.TryDequeue(out Student? current))
{
    Console.WriteLine($"Processing: {current} ");
}