using System.Net.Http.Json;
using BlazorApp1.Models;

namespace BlazorApp1.Services;

public class StudentsApiClient(HttpClient http)
{
    public async Task<IReadOnlyList<StudentDto>> GetStudentsAsync()
    {
        var result = await http.GetFromJsonAsync<List<StudentDto>>("api/students");
        return result ?? [];
    }

    public async Task<StudentDetailsDto?> GetStudentAsync(int id)
    {
        var response = await http.GetAsync($"api/students/{id}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StudentDetailsDto>();
    }

    public async Task<StudentDto> CreateStudentAsync(CreateStudentModel model)
    {
        var response = await http.PostAsJsonAsync("api/students", model);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<StudentDto>())!;
    }

    public async Task<IReadOnlyList<CourseDto>> GetCoursesAsync()
    {
        var result = await http.GetFromJsonAsync<List<CourseDto>>("api/courses");
        return result ?? [];
    }

    public async Task<string?> AssignCourseAsync(int studentId, int courseId)
    {
        var response = await http.PostAsJsonAsync($"api/students/{studentId}/courses", new { courseId });
        if (response.IsSuccessStatusCode)
            return null;

        var error = await response.Content.ReadFromJsonAsync<ApiErrorMessage>();
        return error?.Message ?? "Could not assign this course.";
    }
}
