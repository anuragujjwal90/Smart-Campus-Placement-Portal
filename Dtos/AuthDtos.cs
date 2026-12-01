using System.ComponentModel.DataAnnotations;
namespace SmartCampusPlacementPortal.Dtos;
public class RegisterDto
{
    [Required, MaxLength(100)] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, MinLength(8)] public string Password { get; set; } = string.Empty;
    [Required] public string Department { get; set; } = string.Empty;
    [Range(0, 10)] public decimal CGPA { get; set; }
    [Range(2020, 2100)] public int GraduationYear { get; set; }
}
public class LoginDto { [Required, EmailAddress] public string Email { get; set; } = string.Empty; [Required] public string Password { get; set; } = string.Empty; }
