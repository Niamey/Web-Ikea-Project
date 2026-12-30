using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace IkeaWeb.Models;

public class ApplicationUser : IdentityUser
{
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    public DateOnly? DateOfBirth { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(300)]
    public string? Address { get; set; }
}