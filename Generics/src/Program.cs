using Generics.src;

namespace Generics;

public class Program
{
    static void Main(string[] args)
    {
        Student student1 = new Student(1, "Mahmoud");
        Student student2 = new Student(2, "Ahmed");
        Student student3 = new Student(3, "Mohammed");
        Student student4 = new Student(4, "Ali");

        StudentStore studentStore = new StudentStore();

        studentStore.Add(student1);
        studentStore.Add(student2);
        studentStore.Add(student3);
        studentStore.Add(student4);

        foreach (Student student in studentStore.GetAll())
        {
            Console.WriteLine($"ID: {student.Id} ,Name: {student.Name}");
        }

    }
}
