using System.ComponentModel.DataAnnotations;

public class RegistrationModel
{
    [Required (ErrorMessage = "Name is Required.")]
    public string? Name { get; set; }

    [EmailAddress (ErrorMessage = "Email Format is Incorrect.")]
    public string? Email { get; set; }
}