namespace BlazorApp1.Models;

public record StudentDetailsDto(
    int Id,
    string IndexNumber,
    string FirstName,
    string LastName,
    string Email,
    int Semester,
    IReadOnlyList<CourseDto> Courses);
