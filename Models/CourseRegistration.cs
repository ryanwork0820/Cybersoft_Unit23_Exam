using System.ComponentModel.DataAnnotations;

public class CourseRegistration
{
    [Required(ErrorMessage = "Fullname is required")]
    [MinLength(3, ErrorMessage = "Fullname must longer than 3 characters")]
    public string Fullname { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Phone number is required")]
    [Phone(ErrorMessage = "Invalid phone number")]
    [MinLength(10, ErrorMessage = "Phone number must longer than 10 characters")]
    [MaxLength(12, ErrorMessage = "Phone number must shorter than 12 characters")]
    public string PhoneNumber { get; set; }

    [Required(ErrorMessage = "Course is required")]
    [RegularExpression(
        "^(?!Choose\\.\\.\\.$).+",
        ErrorMessage = "Please not select \"Choose...\"."
    )]
    public string CourseName { get; set; }

    [Required(ErrorMessage = "Study mode is required")]
    public string StudyMode { get; set; }

    [Required(ErrorMessage = "Preferred start date is required")]
    public DateOnly PrefferStartDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public string? AdditionalNotes { get; set; }

    [Required(ErrorMessage = "You must agree to the terms")]
    [Range(typeof(bool), "true", "true", ErrorMessage = "This field must be checked.")]
    public bool IsAgreementChecked { get; set; } = false;
}
