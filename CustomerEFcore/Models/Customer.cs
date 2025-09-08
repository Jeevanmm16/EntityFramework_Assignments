using System.ComponentModel.DataAnnotations;

public class Customer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [RegularExpression(@"^(?!\s*$).+", ErrorMessage = "Name cannot be just whitespace")]

    public string Name { get; set; }

    [EmailAddress(ErrorMessage = "Email invalid")]
    public string Email { get; set; }

    [Range(18, 60, ErrorMessage = "Age must be between 18 and 60")]
    public int Age { get; set; }
}
