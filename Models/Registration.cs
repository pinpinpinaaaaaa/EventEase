using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class Registration
{
    public int EventId { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Full name must be 2 to 60 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    public string? Phone { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the terms to register.")]
    public bool AcceptTerms { get; set; }

    public DateTime RegisteredAt { get; set; }

    public bool CheckedIn { get; set; }
}
