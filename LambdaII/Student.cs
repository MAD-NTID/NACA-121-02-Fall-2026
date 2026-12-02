public class Student
{
    public string Name { get; private set; }
    public int Age { get; private set; }
    public string Major { get; private set; }

    public Student(string name, int age, string major)
    {
        Name = name;
        Age = age;
        Major = major;
    }

    public override string ToString()
    {
        return $"{Name}, {Age}, {Major}";
    }
}