using LMS.CourseDomain;
using LMS.OfflineCourseDomain;
using LMS.OnlineCourseDomain;
using LMS.Services;
using LMS.Storage;
using LMS.StudentDomain;
using LMS.TeacherDomain;

namespace LMS;

class Program
{
    static void Main()
    {
        var courseService = new CourseService(Courses.InitStorage());
        RunCli(courseService);
    }

    private static void RunCli(ICourseService service)
    {
        bool exit = false;
        while (!exit)
        {
            PrintMenu();
            Console.Write("Введите номер действия: ");
            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    ListCourses(service);
                    break;
                case "2":
                    CreateCourse(service);
                    break;
                case "3":
                    RemoveCourse(service);
                    break;
                case "4":
                    AssignTeacher(service);
                    break;
                case "5":
                    EnrollStudent(service);
                    break;
                case "6":
                    ShowStudents(service);
                    break;
                case "7":
                    ShowTeacherCourses(service);
                    break;
                case "0":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Неизвестная команда. Попробуйте еще раз.");
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===== Управление курсами =====");
        Console.WriteLine("1. Показать все курсы");
        Console.WriteLine("2. Добавить курс");
        Console.WriteLine("3. Удалить курс");
        Console.WriteLine("4. Назначить преподавателя");
        Console.WriteLine("5. Записать студента на курс");
        Console.WriteLine("6. Показать студентов курса");
        Console.WriteLine("7. Курсы преподавателя");
        Console.WriteLine("0. Выход");
    }

    private static void ListCourses(ICourseService service)
    {
        var courses = service.GetAllCourses();
        if (courses.Count == 0)
        {
            Console.WriteLine("Курсы отсутствуют.");
            return;
        }

        foreach (var course in courses)
        {
            var typeLabel = course switch
            {
                OnlineCourse => "Онлайн",
                OfflineCourse => "Офлайн",
                _ => "Курс"
            };
            var details = course switch
            {
                OnlineCourse online => $"Платформа: {online.PlatformName}",
                OfflineCourse offline => $"Адрес: {offline.Address}",
                _ => string.Empty
            };

            Console.WriteLine($"[{course.Id}] {course.Title} ({typeLabel}) — преподаватель: {course.Teacher.Name}, студентов: {course.Students.Count}. {details}");
        }
    }

    private static void CreateCourse(ICourseService service)
    {
        Console.WriteLine("Какой тип курса добавить? (online/offline)");
        var type = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

        var id = ReadInt("Введите идентификатор курса: ");
        Console.Write("Введите название курса: ");
        var title = ReadRequired();
        var teacher = ReadTeacher();

        var students = new List<Student>();
        Console.Write("Добавить первого студента? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLowerInvariant() == "y")
        {
            students.Add(ReadStudent());
        }

        Course course = type switch
        {
            "online" => new OnlineCourse(id, title, teacher, students, ReadSpecific("Введите название платформы: ")),
            "offline" => new OfflineCourse(id, title, teacher, students, ReadSpecific("Введите адрес проведения: ")),
            _ => throw new InvalidOperationException("Неизвестный тип курса.")
        };

        try
        {
            service.AddCourse(course);
            Console.WriteLine("Курс успешно добавлен.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при добавлении курса: {ex.Message}");
        }
    }

    private static void RemoveCourse(ICourseService service)
    {
        var id = ReadInt("Введите идентификатор курса для удаления: ");
        var removed = service.RemoveCourse(id);
        Console.WriteLine(removed ? "Курс удален." : "Курс с таким идентификатором не найден.");
    }

    private static void AssignTeacher(ICourseService service)
    {
        var courseId = ReadInt("Введите идентификатор курса: ");
        var teacher = ReadTeacher();
        try
        {
            service.AssignTeacher(courseId, teacher);
            Console.WriteLine("Преподаватель назначен.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Не удалось назначить преподавателя: {ex.Message}");
        }
    }

    private static void EnrollStudent(ICourseService service)
    {
        var courseId = ReadInt("Введите идентификатор курса: ");
        var student = ReadStudent();
        try
        {
            service.EnrollStudent(courseId, student);
            Console.WriteLine("Студент добавлен на курс.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Не удалось записать студента: {ex.Message}");
        }
    }

    private static void ShowStudents(ICourseService service)
    {
        var courseId = ReadInt("Введите идентификатор курса: ");
        try
        {
            var students = service.GetStudents(courseId);
            if (students.Count == 0)
            {
                Console.WriteLine("Студентов пока нет.");
                return;
            }

            foreach (var student in students)
            {
                Console.WriteLine($"[{student.Id}] {student.Name}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    private static void ShowTeacherCourses(ICourseService service)
    {
        var teacherId = ReadInt("Введите идентификатор преподавателя: ");
        var courses = service.GetCoursesByTeacher(teacherId);

        if (courses.Count == 0)
        {
            Console.WriteLine("Для данного преподавателя курсы не найдены.");
            return;
        }

        foreach (var course in courses)
        {
            Console.WriteLine($"[{course.Id}] {course.Title}");
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (int.TryParse(input, out var number))
                return number;

            Console.WriteLine("Некорректное число. Попробуйте снова.");
        }
    }

    private static string ReadRequired()
    {
        while (true)
        {
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("Поле не может быть пустым. Попробуйте снова:");
        }
    }

    private static string ReadSpecific(string prompt)
    {
        Console.Write(prompt);
        return ReadRequired();
    }

    private static Teacher ReadTeacher()
    {
        var id = ReadInt("Введите идентификатор преподавателя: ");
        Console.Write("Введите имя преподавателя: ");
        var name = ReadRequired();
        return new Teacher(id, name);
    }

    private static Student ReadStudent()
    {
        var id = ReadInt("Введите идентификатор студента: ");
        Console.Write("Введите имя студента: ");
        var name = ReadRequired();
        return new Student(id, name);
    }
}