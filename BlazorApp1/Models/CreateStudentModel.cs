using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class CreateStudentModel
{
    [Required]
    public string IndexNumber { get; set; } = string.Empty;

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Range(1, 8)]
    public int Semester { get; set; } = 1;
}
