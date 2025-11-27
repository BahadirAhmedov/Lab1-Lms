using LMS.CourseDomain;
using LMS.TeacherDomain;
using LMS.StudentDomain;

namespace LMS.Services;
public interface ICourseService
{
    void AddCourse(Course course);
    bool RemoveCourse(int courseId);

    void AssignTeacher(int courseId, Teacher teacher);

    void EnrollStudent(int courseId, Student student);
    List<Student> GetStudents(int courseId);

    List<Course> GetCoursesByTeacher(int teacherId);

    Course? GetCourse(int id);
    List<Course> GetAllCourses();
}
