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

        Store<Student> store = new Store<Student>();

        
        
    }
}
