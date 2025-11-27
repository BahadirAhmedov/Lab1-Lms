using LMS.CourseDomain;
using LMS.StudentDomain;
using LMS.TeacherDomain;

namespace LMS.Services;

public class CourseService : ICourseService
{
    private readonly List<Course> _courses;

    public CourseService(IEnumerable<Course>? initialCourses = null)
    {
        _courses = initialCourses?.ToList() ?? new List<Course>();
    }

    public void AddCourse(Course course)
    {
        if (course is null)
            throw new ArgumentNullException(nameof(course));

        if (_courses.Any(existing => existing.Id == course.Id))
            throw new InvalidOperationException($"Course with id {course.Id} already exists.");

        _courses.Add(course);
    }

    public bool RemoveCourse(int courseId)
    {
        var course = _courses.FirstOrDefault(c => c.Id == courseId);
        if (course is null)
            return false;

        _courses.Remove(course);
        return true;
    }

    public void AssignTeacher(int courseId, Teacher teacher)
    {
        if (teacher is null)
            throw new ArgumentNullException(nameof(teacher));

        var course = GetCourseOrThrow(courseId);
        course.Teacher = teacher;
    }

    public void EnrollStudent(int courseId, Student student)
    {
        if (student is null)
            throw new ArgumentNullException(nameof(student));

        var course = GetCourseOrThrow(courseId);

        if (course.Students.Any(s => s.Id == student.Id))
            return;

        course.Students.Add(student);
    }

    public List<Student> GetStudents(int courseId)
    {
        var course = GetCourseOrThrow(courseId);
        return course.Students.ToList();
    }

    public List<Course> GetCoursesByTeacher(int teacherId)
    {
        return _courses
            .Where(c => c.Teacher is not null && c.Teacher.Id == teacherId)
            .ToList();
    }

    public Course? GetCourse(int id)
    {
        return _courses.FirstOrDefault(c => c.Id == id);
    }

    public List<Course> GetAllCourses()
    {
        return _courses.ToList();
    }

    private Course GetCourseOrThrow(int id) =>
        GetCourse(id) ?? throw new ArgumentException($"Course with id {id} was not found.", nameof(id));
}

