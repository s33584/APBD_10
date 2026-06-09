using BlazorApp1.Models;

namespace BlazorApp1.Services;

public class InMemoryStore
{
    private readonly List<StudentDto> _students =
    [
        new(1, "s12345", "Jan", "Kowalski", "jan.kowalski@example.com", 3),
        new(2, "s23456", "Anna", "Nowak", "anna.nowak@example.com", 5),
        new(3, "s34567", "Piotr", "Wiśniewski", "piotr.wisniewski@example.com", 2)
    ];

    private readonly List<CourseDto> _courses =
    [
        new(1, "APBD", 6),
        new(2, "TPO", 5),
        new(3, "NAI", 4),
        new(4, "PPY", 5)
    ];

    private readonly List<StudentCourseDto> _assignments =
    [
        new(1, 1, DateTime.UtcNow.AddDays(-30)),
        new(1, 2, DateTime.UtcNow.AddDays(-20)),
        new(2, 3, DateTime.UtcNow.AddDays(-10))
    ];

    private int _nextStudentId = 4;

    public IReadOnlyList<StudentDto> GetStudents() => _students;

    public StudentDetailsDto? GetStudent(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student is null) return null;

        var courses = _assignments
            .Where(a => a.StudentId == id)
            .Select(a => _courses.First(c => c.Id == a.CourseId))
            .ToList();

        return new StudentDetailsDto(
            student.Id,
            student.IndexNumber,
            student.FirstName,
            student.LastName,
            student.Email,
            student.Semester,
            courses);
    }

    public StudentDto CreateStudent(CreateStudentModel request)
    {
        var student = new StudentDto(
            _nextStudentId++,
            request.IndexNumber,
            request.FirstName,
            request.LastName,
            request.Email,
            request.Semester);

        _students.Add(student);
        return student;
    }

    public IReadOnlyList<CourseDto> GetCourses() => _courses;

    public (StudentCourseDto? Assignment, string? Error) AssignCourse(int studentId, int courseId)
    {
        if (_students.All(s => s.Id != studentId) || _courses.All(c => c.Id != courseId))
            return (null, "Student or course was not found.");

        if (_assignments.Any(a => a.StudentId == studentId && a.CourseId == courseId))
        {
            var courseName = _courses.First(c => c.Id == courseId).Name;
            return (null, $"This student already has {courseName} assigned.");
        }

        var assignment = new StudentCourseDto(studentId, courseId, DateTime.UtcNow);
        _assignments.Add(assignment);
        return (assignment, null);
    }
}
