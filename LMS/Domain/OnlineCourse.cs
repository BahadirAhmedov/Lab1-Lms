using LMS.CourseDomain;
using LMS.TeacherDomain;
using LMS.StudentDomain;

namespace LMS.OnlineCourseDomain;

public class OnlineCourse : Course
{
    public string PlatformName { get; set; }


    public OnlineCourse(int id, string title, Teacher teacher, List<Student> students, string platformName) 
    : base(id, title, teacher, students)
    {
        PlatformName = platformName;
    }
}

