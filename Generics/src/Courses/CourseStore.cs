using Generics.Students;

namespace Generics.Courses;

public class CourseStore
{
    private readonly List<Course> _courses = new List<Course>();

    public void Add(Course course)
    {
        _courses.Add(course);
    }

    public Course? GetByID(int id)
    {
        foreach (Course course in _courses)
        {
            if (course.Id == id)
                return course;
        }
        return null;
    }

    public IEnumerable<Course> GetAll()
    {
        return _courses;
    }

    public void Remove(int id)
    {
        for (int i = 0; i < _courses.Count; i++)
        {
            if (_courses[i].Id == id)
                _courses.RemoveAt(i);
        }
    }
}
