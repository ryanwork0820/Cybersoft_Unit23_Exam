using System.ComponentModel.DataAnnotations;

public class Customer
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

    [MinLength(5, ErrorMessage = "Address must longer than 5 characters")]
    public string Address { get; set; }

    [Required(ErrorMessage = "Message is required")]
    [MinLength(10, ErrorMessage = "Message must longer than 10 characters")]
    public string Message { get; set; }

    [Required(ErrorMessage = "Consultation service is required")]
    [RegularExpression(
        "^(?!Choose\\.\\.\\.$).+",
        ErrorMessage = "Please not select \"Choose...\"."
    )]
    public string ConsultService { get; set; }

    [Required(ErrorMessage = "You must agree to the terms")]
    [Range(typeof(bool), "true", "true", ErrorMessage = "This field must be checked.")]
    public bool IsAgreementChecked { get; set; } = false;
}
