using System.Security.Principal;

Student s1 = new Student("Ali", "Bayramov", 20, "SE201");
Student s2 = new Student("Murad", "Asgarov", 22, "SE201");
Student s3 = new Student("Akif", "Babayev", 33, "SE201");

s1.PrintInfo();
s2.PrintInfo();
s3.PrintInfo();

public class Student
{
    public string Name;
    public string Surname;
    public int Age;
    public string Group;
    public Student(string name, string surname, int age, string group)
    {
        Name = name;
        Surname = surname;
        Age = age;
        Group = group;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Name: {Name}, Surname: {Surname}, Age: {Age}, Group: {Group}");
    }
}