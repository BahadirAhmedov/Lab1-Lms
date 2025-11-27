// using LMS.CourseDomain;
using LMS.CourseDomain;
using LMS.OnlineCourseDomain;
using LMS.OfflineCourseDomain;
using LMS.TeacherDomain;
using LMS.StudentDomain;

namespace LMS.Storage;

public static class Courses
{
    public static List<Course> InitStorage()
    {
        var teacher1 = new Teacher(1, "John Smith");
        var teacher2 = new Teacher(2, "Emily Brown");

        var students = new List<Student>()
        {
            new Student(1, "Alice"),
            new Student(2, "Mark"),
        };

        List<Course> courses = new List<Course>()
        {
            new OnlineCourse(
                id: 1,
                title: "C# Backend Development",
                teacher: teacher1,
                students: new List<Student>() { students[0] },
                platformName: "Udemy"
            ),

            new OfflineCourse(
                id: 2,
                title: "Algorithms and Data Structures",
                teacher: teacher2,
                students: new List<Student>() { students[1] },
                address: "New York, 5th Avenue, Room 10"
            )
        };

        return courses;
    }
}
