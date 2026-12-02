// A list of string, for each, create a temporary object with name, and length of name variables
// Use lambda and LINQ select
List<string> names = new List<string> {"Isaiah", "Abhik", "Shamik"};

// This is the LINQ approach using a temporary class obj of unknown type
var namesTempObjs = names.Select(name => new { name,  totalLetters = name.Length});
foreach(var nameObj in namesTempObjs)
    Console.WriteLine($"{nameObj.name} - {nameObj.totalLetters}");

// This is the traditional approach using a Name class - result is same as above
var namesTempObjx = names.Select(name => new Name(name, name.Length));
foreach(var nameObj in namesTempObjx)
    Console.WriteLine($"{nameObj.Value} - {nameObj.Length}");

var personAge = new []
{
    new {Name = "Isaiah", Age = 18},
    new {Name = "Abhik", Age = 20},
    new {Name = "Shamik", Age = 17}
};

// Using Lambda and LINQ add 5 years to the age for each person
var personAgeIn5Years = personAge.Select(Person => new {
    Person.Name, 
    OriginalAge = Person.Age,
    AgeIn5Years = Person.Age + 5
});

foreach(var person in personAgeIn5Years) 
    Console.WriteLine($"{person.Name} with current age {person.OriginalAge} will be {person.AgeIn5Years} years old in 5 years");

List<int> numbers = new List<int> {1, 2, 3, 4, 5, 6, 7, 8, 9, 10};
var multipleOfThree = numbers.Select(number => new {
    number, 
    multipleOfThree = number % 3 == 0
});

Console.Write("Numbers that are multiple of 3: ");
foreach(var number in multipleOfThree)
    if(number.multipleOfThree)
        Console.Write($"{number.number}, ");

Console.WriteLine("\n");


List<Student> students = new List<Student>()
{
    new Student("Isaiah", 18, "IT"),
    new Student("Abhik", 19, "ACT"),
    new Student("Shamik", 17, "ACT"),
};

Console.WriteLine();
Console.WriteLine("Find all the student who major in ACT");
List<Student> studentsWhoMajorInACT = students.FindAll(
    person => person.Major == "ACT"
);

foreach(Student student in studentsWhoMajorInACT)
    Console.WriteLine(student);

Console.WriteLine();
Console.WriteLine("Find all students whose age is 18+ and Majors in IT");
var student18plusWhoMajorACT =  
    students
        .FindAll(student => student.Age >= 18 && student.Major == "ACT")
        .GroupBy(student => student.Major);

foreach(var group in student18plusWhoMajorACT)
{
    Console.WriteLine($"Group: {group.Key}");

    foreach(var student in group)
    {
        Console.WriteLine(student);
    }
}
    