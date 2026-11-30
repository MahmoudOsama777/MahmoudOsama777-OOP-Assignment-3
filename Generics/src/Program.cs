using Generics.Interfaces;
using Generics.Models;

namespace Generics;

public class Program
{
    static void Main(string[] args)
    {
        Student student1 = new Student(1, "Mahmoud");
        Student student2 = new Student(2, "Ahmed");
        Student student3 = new Student(3, "Mohammed");
        Student student4 = new Student(4, "Ali");
        Student student5 = new Student(5, "Osama");

        Store<Student> studentStore = new Store<Student>();

        studentStore.Add(student1);
        studentStore.Add(student2);
        studentStore.Add(student3);
        studentStore.Add(student4);
        studentStore.Add(student5);

        Course course1 = new Course(1, "OOP", 150.00m);
        Course course2 = new Course(2, "Data Structure", 550.00m);
        Course course3 = new Course(3, "Algorithn", 250.00m);

        Store<Course> courseStore = new Store<Course>();

        courseStore.Add(course1);
        courseStore.Add(course2);
        courseStore.Add(course3);

        for (int i = 1; i <= 5; i++)
        {
            Student? s = studentStore.GetByID(i);
            Console.WriteLine($"Id: {s!.Id}, Name: {s.Name}");
        }

        Console.WriteLine();

        for (int i = 1; i <= 3; i++)
        {
            Course? s = courseStore.GetByID(i);
            Console.WriteLine($"Id: {s!.Id}, Title: {s.Title}, Price: {s.Price:c}");
        }

        Console.WriteLine();

        try
        {
            studentStore.Add(student1);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine();
        var students = studentStore.GetAll();

        foreach(var studnet in students.Page(1,2))
        {
            Console.WriteLine($"Id: {studnet.Key}, Name: {studnet.Value.Name}");
        }

        //new Store<string>();




    }
}
