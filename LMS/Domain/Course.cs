using LMS.StudentDomain;
using LMS.TeacherDomain;

namespace LMS.CourseDomain;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; }
    public Teacher Teacher { get; set; }
    public List<Student> Students { get; set; } = new();

    public Course(int id, string title, Teacher teacher, List<Student> students)
    {
        Id = id;
        Title = title;
        Teacher = teacher;
        Students = students;
    }


}

