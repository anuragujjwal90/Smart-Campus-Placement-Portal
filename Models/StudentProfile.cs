using System.ComponentModel.DataAnnotations;
namespace SmartCampusPlacementPortal.Models;
public class StudentProfile
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string FullName { get; set; } = string.Empty;
    [Required, MaxLength(50)] public string Department { get; set; } = string.Empty;
    [Range(0, 10)] public decimal CGPA { get; set; }
    [Range(2020, 2100)] public int GraduationYear { get; set; }
    public string? ResumePath { get; set; }
    [Required] public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
}
