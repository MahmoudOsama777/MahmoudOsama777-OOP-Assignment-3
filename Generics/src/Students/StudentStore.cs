namespace Generics.Students;

public class StudentStore
{
    private readonly List<Student> _students = new List<Student>();

    public void Add(Student student)
    {
        _students.Add(student);
    }

    public Student? GetByID(int id)
    {
        foreach (Student student in _students)
        {
            if (student.Id == id)
                return student;
        }
        return null;
    }

    public IEnumerable<Student> GetAll()
    {
        return _students;
    }

    public void Remove(int id)
    {
        for (int i = 0; i < _students.Count; i++)
        {
            if (_students[i].Id == id)
                _students.RemoveAt(i);
        }
    }
}
