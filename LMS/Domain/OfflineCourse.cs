using LMS.CourseDomain;
using LMS.TeacherDomain;
using LMS.StudentDomain;


namespace LMS.OfflineCourseDomain;
public class OfflineCourse : Course
{
    public string Address { get; set; }

    public OfflineCourse(int id, string title, Teacher teacher, List<Student> students, string address) 
    : base(id, title, teacher, students)
    {
        Address = address;
    }

}
