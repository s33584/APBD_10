using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class AssignCourseModel
{
    [Required(ErrorMessage = "Select a course.")]
    public int? CourseId { get; set; }
}
