using System.ComponentModel.DataAnnotations;
namespace SmartCampusPlacementPortal.Dtos;
public class UpdateStudentProfileDto
{
    [Required, MaxLength(100)] public string FullName { get; set; } = string.Empty;
    [Required, MaxLength(50)] public string Department { get; set; } = string.Empty;
    [Range(0, 10)] public decimal CGPA { get; set; }
    [Range(2020, 2100)] public int GraduationYear { get; set; }
}
