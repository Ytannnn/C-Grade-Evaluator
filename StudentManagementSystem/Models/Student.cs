using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models;

public class Student
{
    [Display(Name = "Student ID")]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Full Name is required.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course is required.")]
    [Display(Name = "Course")]
    public string Course { get; set; } = string.Empty;

    [Required(ErrorMessage = "Year Level is required.")]
    [Range(1, 4, ErrorMessage = "Year Level must be between 1 and 4.")]
    [Display(Name = "Year Level")]
    public int YearLevel { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;
}
