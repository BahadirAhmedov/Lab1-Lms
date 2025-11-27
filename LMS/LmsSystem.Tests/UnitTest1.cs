using LMS.CourseDomain;
using LMS.OfflineCourseDomain;
using LMS.OnlineCourseDomain;
using LMS.Services;
using LMS.StudentDomain;
using LMS.TeacherDomain;

namespace LmsSystem.Tests;

public class CourseServiceTests
{
    [Fact]
    public void AddCourse_ShouldPersistNewCourse()
    {
        var service = CreateService();
        var newCourse = new OfflineCourse(2, "Algorithms", new Teacher(2, "Alice"), new List<Student>(), "Room 42");

        service.AddCourse(newCourse);

        var allCourses = service.GetAllCourses();
        Assert.Equal(2, allCourses.Count);
        Assert.Contains(allCourses, c => c.Id == 2 && c.Title == "Algorithms");
    }

    [Fact]
    public void AddCourse_ShouldThrow_WhenIdAlreadyExists()
    {
        var service = CreateService();
        var duplicate = new OnlineCourse(1, "Duplicate", new Teacher(3, "Mark"), new List<Student>(), "Coursera");

        Assert.Throws<InvalidOperationException>(() => service.AddCourse(duplicate));
    }

    [Fact]
    public void RemoveCourse_ShouldReturnTrue_WhenCourseExists()
    {
        var service = CreateService();

        var removed = service.RemoveCourse(1);

        Assert.True(removed);
        Assert.Empty(service.GetAllCourses());
    }

    [Fact]
    public void AssignTeacher_ShouldReplaceExistingTeacher()
    {
        var service = CreateService();
        var newTeacher = new Teacher(5, "New Teacher");

        service.AssignTeacher(1, newTeacher);

        var course = service.GetCourse(1);
        Assert.NotNull(course);
        Assert.Equal(5, course!.Teacher.Id);
        Assert.Equal("New Teacher", course.Teacher.Name);
    }

    [Fact]
    public void EnrollStudent_ShouldAddOnlyUniqueStudents()
    {
        var service = CreateService();
        var newStudent = new Student(10, "Eva");

        service.EnrollStudent(1, newStudent);
        service.EnrollStudent(1, newStudent);

        var students = service.GetStudents(1);
        Assert.Equal(2, students.Count);
        Assert.Equal(1, students.Count(s => s.Id == 10));
    }

    [Fact]
    public void GetCoursesByTeacher_ShouldReturnOnlyTeacherCourses()
    {
        var teacher = new Teacher(2, "Alice");
        var service = new CourseService(new List<Course>
        {
            new OnlineCourse(1, "C#", teacher, new List<Student>(), "Udemy"),
            new OfflineCourse(2, "Math", new Teacher(3, "Bob"), new List<Student>(), "Room 1"),
            new OfflineCourse(3, "Physics", teacher, new List<Student>(), "Room 2")
        });

        var courses = service.GetCoursesByTeacher(2);

        Assert.Equal(2, courses.Count);
        Assert.All(courses, c => Assert.Equal(2, c.Teacher.Id));
    }

    private static CourseService CreateService()
    {
        var teacher = new Teacher(1, "John");
        var students = new List<Student> { new Student(1, "Anna") };
        var seed = new List<Course>
        {
            new OnlineCourse(1, "C# Basics", teacher, students, "Udemy")
        };

        return new CourseService(seed);
    }
}
