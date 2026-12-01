using System.ComponentModel.DataAnnotations;
namespace SmartCampusPlacementPortal.Dtos;
public class CreateJobDto
{
    [Required, MaxLength(120)] public string CompanyName { get; set; } = string.Empty;
    [Required, MaxLength(120)] public string JobTitle { get; set; } = string.Empty;
    [Range(0, 1000)] public decimal PackageLpa { get; set; }
    [Required] public string Location { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string Eligibility { get; set; } = string.Empty;
    public DateTime ApplicationDeadline { get; set; }
}
public class UpdateApplicationStatusDto { [Required] public string Status { get; set; } = string.Empty; }
